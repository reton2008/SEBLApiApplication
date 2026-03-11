CREATE OR REPLACE PACKAGE BODY PKG_DYNAMIC_REPORT AS

    -- Get hierarchical menu structure
    PROCEDURE GetMenuHierarchy(
        p_module_id IN NUMBER DEFAULT NULL,
        p_user_id IN NVARCHAR2 DEFAULT NULL,
        p_cursor OUT ref_cursor
    ) AS
    BEGIN
        OPEN p_cursor FOR
        SELECT
            m.menu_id,
            m.menu_title,
            m.parent_menu_id,
            m.navigate_url,
            m.image_url,
            m.report_order,
            m.module_id,
            m.menu_type,
            m.is_active,
            (SELECT COUNT(*) FROM CPOINT_RPT_MENU_MASTER sm
             WHERE sm.parent_menu_id = m.menu_id AND sm.is_active = 1) as child_count,
            (CASE WHEN rc.menu_id IS NOT NULL THEN 1 ELSE 0 END) as has_report
        FROM CPOINT_RPT_MENU_MASTER m
        LEFT JOIN CPOINT_RPT_CONFIG_MAST rc ON m.menu_id = rc.menu_id
        WHERE m.is_active = 1
        AND (p_module_id IS NULL OR m.module_id = p_module_id)
        ORDER BY m.module_id, m.parent_menu_id, m.report_order;
    END GetMenuHierarchy;

    -- Get report menu for specific parent
    PROCEDURE GetReportMenu(
        p_parent_menu_id IN NUMBER,
        p_user_id IN NVARCHAR2 DEFAULT NULL,
        p_cursor OUT ref_cursor
    ) AS
    BEGIN
        OPEN p_cursor FOR
        SELECT
            m.menu_id,
            m.menu_title,
            m.navigate_url,
            m.image_url,
            rc.report_nm,
            rc.report_type,
            rc.output_format
        FROM CPOINT_RPT_MENU_MASTER m
        INNER JOIN CPOINT_RPT_CONFIG_MAST rc ON m.menu_id = rc.menu_id
        WHERE (p_parent_menu_id IS NULL OR m.parent_menu_id = p_parent_menu_id)
        AND m.is_active = 1
        AND m.menu_type = 'REPORT'
        ORDER BY m.report_order;
    END GetReportMenu;

    -- Get report configuration
    PROCEDURE GetReportConfig(
        p_menu_id IN NUMBER,
        p_cursor OUT ref_cursor
    ) AS
    BEGIN
        OPEN p_cursor FOR
        SELECT
            menu_id,
            conn_id,
            report_nm,
            report_file_nm,
            stored_proc_nm,
            command_timeout,
            report_type,
            output_format,
            chart_type,
            is_cached,
            cache_duration,
            max_rows,
            is_exportable,
            export_formats
        FROM CPOINT_RPT_CONFIG_MAST
        WHERE menu_id = p_menu_id;
    END GetReportConfig;

    -- Get report parameters with control data
    PROCEDURE GetReportParameters(
        p_menu_id IN NUMBER,
        p_user_id IN NVARCHAR2 DEFAULT NULL,
        p_cursor OUT ref_cursor
    ) AS
    BEGIN
        OPEN p_cursor FOR
        SELECT
            p.menu_id,
            p.sl_no,
            p.parameter_nm,
            p.parameter_caption,
            p.parameter_datatype,
            p.parameter_maxlength,
            p.default_value,
            p.is_mandatory,
            p.is_readonly,
            p.is_visible,
            p.control_type,
            p.cntrl_id,
            cm.cntrl_nm,
            cm.stored_proc_name,
            cm.data_value_field,
            cm.data_text_field
        FROM CPOINT_RPT_CONFIG_PARAM p
        LEFT JOIN CPOINT_RPT_CNTRL_MAST cm ON p.cntrl_id = cm.cntrl_id AND cm.enable_flag = 1
        WHERE p.menu_id = p_menu_id
        ORDER BY p.sl_no;
    END GetReportParameters;

    -- Get control data for dropdowns
    PROCEDURE GetControlData(
        p_cntrl_id IN NUMBER,
        p_parent_value IN VARCHAR2 DEFAULT NULL,
        p_search_text IN VARCHAR2 DEFAULT NULL,
        p_cursor OUT ref_cursor
    ) AS
        v_sql VARCHAR2(4000);
    BEGIN
        DECLARE
            v_proc_name VARCHAR2(100);
            v_value_field VARCHAR2(100);
            v_text_field VARCHAR2(100);
        BEGIN
            SELECT stored_proc_name, data_value_field, data_text_field
            INTO v_proc_name, v_value_field, v_text_field
            FROM CPOINT_RPT_CNTRL_MAST
            WHERE cntrl_id = p_cntrl_id
            AND enable_flag = 1;

            IF v_proc_name IS NOT NULL THEN
                v_sql := 'BEGIN ' || v_proc_name || '(:p_parent, :p_search, :p_cursor); END;';
                EXECUTE IMMEDIATE v_sql USING IN p_parent_value, IN p_search_text, OUT p_cursor;
            ELSE
                OPEN p_cursor FOR
                SELECT
                    item_value,
                    item_text,
                    enable_flag,
                    report_order
                FROM CPOINT_RPT_CNTRL_ITEM_VAL
                WHERE cntrl_id = p_cntrl_id
                AND enable_flag = 1
                AND (p_parent_value IS NULL OR parent_value = p_parent_value)
                AND (p_search_text IS NULL OR UPPER(item_text) LIKE '%' || UPPER(p_search_text) || '%')
                ORDER BY report_order;
            END IF;
        EXCEPTION
            WHEN NO_DATA_FOUND THEN
                OPEN p_cursor FOR
                SELECT NULL as item_value, 'No data found' as item_text, 1 as enable_flag, 1 as report_order
                FROM DUAL WHERE 1 = 0;
        END;
    END GetControlData;

    -- Log report execution helper
    PROCEDURE LogReportExecutionHelper(
        p_menu_id IN NUMBER,
        p_user_id IN NVARCHAR2,
        p_parameters IN CLOB,
        p_row_count IN NUMBER,
        p_execution_time IN NUMBER,
        p_status IN NVARCHAR2,
        p_error_message IN CLOB DEFAULT NULL,
        p_ip_address IN NVARCHAR2 DEFAULT NULL,
        p_session_id IN NVARCHAR2 DEFAULT NULL
    ) AS
    BEGIN
        INSERT INTO CPOINT_RPT_EXECUTION_LOG (
            menu_id,
            user_id,
            execution_date,
            parameters_used,
            row_count,
            execution_time,
            status,
            error_message,
            ip_address,
            session_id
        ) VALUES (
            p_menu_id,
            p_user_id,
            SYSDATE,
            p_parameters,
            p_row_count,
            p_execution_time,
            p_status,
            p_error_message,
            p_ip_address,
            p_session_id
        );

        COMMIT;
    EXCEPTION
        WHEN OTHERS THEN
            NULL;
    END LogReportExecutionHelper;

    -- Parse JSON parameters
    FUNCTION Parse_Json_Parameters(p_json CLOB) RETURN param_table IS
        v_params param_table := param_table();
        v_json JSON_OBJECT_T;
        v_keys JSON_KEY_LIST;
    BEGIN
        IF p_json IS NULL OR TRIM(p_json) = '' OR p_json = '{}' THEN
            RETURN v_params;
        END IF;

        BEGIN
            v_json := JSON_OBJECT_T(p_json);
            v_keys := v_json.get_keys();

            FOR i IN 1..v_keys.COUNT LOOP
                v_params.EXTEND;
                v_params(v_params.LAST) := param_record(
                    param_name => v_keys(i),
                    param_value => v_json.get_string(v_keys(i)),
                    param_datatype => NULL,
                    is_mandatory => NULL
                );
            END LOOP;

        EXCEPTION
            WHEN OTHERS THEN
                -- If JSON parsing fails, try simple key=value format
                DECLARE
                    v_temp_str VARCHAR2(4000) := REPLACE(REPLACE(p_json, '{', ''), '}', '');
                    v_pairs DBMS_SQL.VARCHAR2_TABLE;
                    v_pair VARCHAR2(4000);
                BEGIN
                    SELECT REGEXP_SUBSTR(v_temp_str, '[^,]+', 1, LEVEL)
                    BULK COLLECT INTO v_pairs
                    FROM DUAL
                    CONNECT BY REGEXP_SUBSTR(v_temp_str, '[^,]+', 1, LEVEL) IS NOT NULL;

                    FOR i IN 1..v_pairs.COUNT LOOP
                        v_pair := TRIM(v_pairs(i));
                        IF INSTR(v_pair, ':') > 0 THEN
                            v_params.EXTEND;
                            v_params(v_params.LAST) := param_record(
                                param_name => TRIM(REPLACE(SUBSTR(v_pair, 1, INSTR(v_pair, ':')-1), '"', '')),
                                param_value => TRIM(REPLACE(SUBSTR(v_pair, INSTR(v_pair, ':')+1), '"', '')),
                                param_datatype => NULL,
                                is_mandatory => NULL
                            );
                        END IF;
                    END LOOP;
                END;
        END;

        RETURN v_params;
    END Parse_Json_Parameters;

    -- Get parameter configuration from database
    FUNCTION Get_Parameter_Config(p_menu_id IN NUMBER) RETURN param_table IS
        v_params param_table := param_table();
    BEGIN
        FOR rec IN (
            SELECT
                parameter_nm,
                parameter_datatype,
                is_mandatory,
                default_value
            FROM CPOINT_RPT_CONFIG_PARAM
            WHERE menu_id = p_menu_id
            ORDER BY sl_no
        ) LOOP
            v_params.EXTEND;
            v_params(v_params.LAST) := param_record(
                param_name => rec.parameter_nm,
                param_value => rec.default_value,
                param_datatype => rec.parameter_datatype,
                is_mandatory => rec.is_mandatory
            );
        END LOOP;

        RETURN v_params;
    END Get_Parameter_Config;

    -- Validate mandatory parameters
    FUNCTION Validate_Mandatory_Parameters(
        p_params IN param_table,
        p_param_config IN param_table
    ) RETURN VARCHAR2 IS
        v_error_msg VARCHAR2(4000) := NULL;
        v_found BOOLEAN;
    BEGIN
        IF p_param_config.COUNT = 0 THEN
            RETURN NULL;
        END IF;

        FOR i IN 1..p_param_config.COUNT LOOP
          dbms_output.put_line(p_param_config(i).is_mandatory);
            IF p_param_config(i).is_mandatory = '1' THEN
                v_found := FALSE;

                -- Check if mandatory parameter is provided
                IF p_params.COUNT > 0 THEN
                    FOR j IN 1..p_params.COUNT LOOP
                        IF UPPER(p_params(j).param_name) = UPPER(p_param_config(i).param_name) THEN
                            IF p_params(j).param_value IS NOT NULL AND TRIM(p_params(j).param_value) != '' THEN
                                v_found := TRUE;
                                EXIT;
                            END IF;
                        END IF;
                    END LOOP;
                END IF;

                -- Also check default value
                IF NOT v_found AND p_param_config(i).param_value IS NOT NULL AND
                   TRIM(p_param_config(i).param_value) != '' THEN
                    v_found := TRUE;
                END IF;

                IF NOT v_found THEN
                    v_error_msg := 'Mandatory parameter "' || p_param_config(i).param_name || '" is missing or empty.';
                    RETURN v_error_msg;
                END IF;
            END IF;
        END LOOP;

        RETURN NULL;
    END Validate_Mandatory_Parameters;

    -- Main ExecuteDynamicReport procedure - DYNAMIC VERSION
    PROCEDURE ExecuteDynamicReport(
        p_menu_id IN NUMBER,
        p_parameters IN CLOB,
        p_user_id IN NVARCHAR2,
        p_page_number IN NUMBER DEFAULT 1,
        p_page_size IN NUMBER DEFAULT 100,
        p_sort_column IN NVARCHAR2 DEFAULT NULL,
        p_sort_direction IN NVARCHAR2 DEFAULT 'ASC',
        p_cursor OUT ref_cursor,
        p_total_count OUT NUMBER,
        p_error_message OUT NVARCHAR2
    ) AS
        v_report_config CPOINT_RPT_CONFIG_MAST%ROWTYPE;
        v_params param_table;
        v_param_config param_table;
        v_start_time TIMESTAMP;
        v_end_time TIMESTAMP;
        v_execution_time NUMBER;
        v_error_msg VARCHAR2(4000);
        v_proc_name VARCHAR2(100);
        v_dynamic_sql VARCHAR2(4000);
        v_param_value VARCHAR2(4000);
        v_mandatory_error VARCHAR2(4000);
        v_all_params param_table;
    BEGIN
        p_error_message := NULL;
        p_total_count := 0;
        v_start_time := SYSTIMESTAMP;

        -- Get report configuration
        BEGIN
            SELECT * INTO v_report_config
            FROM CPOINT_RPT_CONFIG_MAST
            WHERE menu_id = p_menu_id;
        EXCEPTION
            WHEN NO_DATA_FOUND THEN
                p_error_message := 'Report configuration not found for menu_id: ' || p_menu_id;
                RETURN;
        END;

        v_proc_name := v_report_config.stored_proc_nm;

        IF v_proc_name IS NULL THEN
            p_error_message := 'Stored procedure not configured';
            RETURN;
        END IF;

        -- Get parameter configuration
        v_param_config := Get_Parameter_Config(p_menu_id);

        -- Parse input parameters
        v_params := Parse_Json_Parameters(p_parameters);

        -- Validate mandatory parameters
        v_mandatory_error := Validate_Mandatory_Parameters(v_params, v_param_config);
        IF v_mandatory_error IS NOT NULL THEN
            p_error_message := v_mandatory_error;
            RETURN;
        END IF;

        -- Build combined parameters list (input + defaults)
        -- Start with configuration defaults
        v_all_params := v_param_config;

        -- Override with input values
        IF v_params.COUNT > 0 THEN
            FOR i IN 1..v_params.COUNT LOOP
                FOR j IN 1..v_all_params.COUNT LOOP
                    IF UPPER(v_all_params(j).param_name) = UPPER(v_params(i).param_name) THEN
                        v_all_params(j).param_value := v_params(i).param_value;
                        EXIT;
                    END IF;
                END LOOP;
            END LOOP;
        END IF;

        -- Build dynamic SQL call
        v_dynamic_sql := 'BEGIN ' || v_proc_name || '(';

        -- Add all parameters in order from configuration
        FOR i IN 1..v_all_params.COUNT LOOP
            v_param_value := v_all_params(i).param_value;

            IF v_param_value IS NULL THEN
                -- For NULL values, pass as NULL
                v_dynamic_sql := v_dynamic_sql || 'NULL';
            ELSIF UPPER(v_param_value) = 'SYSDATE' THEN
                v_dynamic_sql := v_dynamic_sql || 'SYSDATE';
            ELSIF UPPER(v_param_value) = 'TRUNC(SYSDATE)' THEN
                v_dynamic_sql := v_dynamic_sql || 'TRUNC(SYSDATE)';
            ELSIF UPPER(v_all_params(i).param_datatype) = 'NUMBER' THEN
                -- Try to convert to number
                BEGIN
                    v_dynamic_sql := v_dynamic_sql || TO_NUMBER(v_param_value);
                EXCEPTION
                    WHEN OTHERS THEN
                        p_error_message := 'Invalid number for parameter ' || v_all_params(i).param_name || ': ' || v_param_value;
                        RETURN;
                END;
            ELSIF UPPER(v_all_params(i).param_datatype) = 'DATE' THEN
                -- Handle date parameters
                v_dynamic_sql := v_dynamic_sql || 'TO_DATE(''' || v_param_value || ''', ''YYYY-MM-DD'')';
            ELSE
                -- String parameters
                v_dynamic_sql := v_dynamic_sql || '''' || REPLACE(v_param_value, '''', '''''') || '''';
            END IF;

            -- Add comma if not last parameter
            IF i < v_all_params.COUNT THEN
                v_dynamic_sql := v_dynamic_sql || ', ';
            END IF;
        END LOOP;

        -- Add pagination and cursor parameters if the procedure supports them
        -- Check if procedure expects pagination parameters (you might need to adjust this logic)
        -- For now, we'll assume the procedure only expects the configured parameters plus cursor

        v_dynamic_sql := v_dynamic_sql || ', :p_cursor); END;';

        BEGIN
            -- Execute the dynamic SQL
            EXECUTE IMMEDIATE v_dynamic_sql USING OUT p_cursor;

            -- For simple implementation, set total count to -1 (unknown)
            -- In a real implementation, you might want to count the rows
            p_total_count := -1;

        EXCEPTION
            WHEN OTHERS THEN
                v_error_msg := SUBSTR(SQLERRM, 1, 4000);
                p_error_message := 'Error executing procedure ' || v_proc_name || ': ' || v_error_msg;

                -- Log error
                LogReportExecutionHelper(
                    p_menu_id => p_menu_id,
                    p_user_id => p_user_id,
                    p_parameters => p_parameters,
                    p_row_count => 0,
                    p_execution_time => 0,
                    p_status => 'ERROR',
                    p_error_message => v_error_msg
                );
                RETURN;
        END;

        v_end_time := SYSTIMESTAMP;
        v_execution_time := EXTRACT(SECOND FROM (v_end_time - v_start_time)) * 1000;

        -- Log successful execution
        LogReportExecutionHelper(
            p_menu_id => p_menu_id,
            p_user_id => p_user_id,
            p_parameters => p_parameters,
            p_row_count => 0, -- Unknown in this implementation
            p_execution_time => v_execution_time,
            p_status => 'SUCCESS'
        );

    EXCEPTION
        WHEN OTHERS THEN
            v_error_msg := SUBSTR(SQLERRM, 1, 4000);
            p_error_message := 'Unexpected error: ' || v_error_msg;

            v_end_time := SYSTIMESTAMP;
            v_execution_time := EXTRACT(SECOND FROM (v_end_time - v_start_time)) * 1000;

            LogReportExecutionHelper(
                p_menu_id => p_menu_id,
                p_user_id => p_user_id,
                p_parameters => p_parameters,
                p_row_count => 0,
                p_execution_time => v_execution_time,
                p_status => 'ERROR',
                p_error_message => v_error_msg
            );
    END ExecuteDynamicReport;

    -- Export report data
    PROCEDURE ExportReportData(
        p_menu_id IN NUMBER,
        p_parameters IN CLOB,
        p_export_format IN NVARCHAR2,
        p_user_id IN NVARCHAR2,
        p_file_content OUT BLOB,
        p_file_name OUT NVARCHAR2,
        p_error_message OUT NVARCHAR2
    ) AS
        v_cursor ref_cursor;
        v_total_count NUMBER;
        v_report_name NVARCHAR2(100);
        v_export_formats NVARCHAR2(50);
    BEGIN
        p_error_message := NULL;

        -- Get report name and allowed export formats
        BEGIN
            SELECT report_nm, export_formats
            INTO v_report_name, v_export_formats
            FROM CPOINT_RPT_CONFIG_MAST
            WHERE menu_id = p_menu_id;

            -- Check if format is allowed
            IF v_export_formats IS NOT NULL AND
               NOT (',' || v_export_formats || ',' LIKE '%,' || p_export_format || ',%') THEN
                p_error_message := 'Export format ' || p_export_format || ' not allowed for this report';
                RETURN;
            END IF;

        EXCEPTION
            WHEN NO_DATA_FOUND THEN
                p_error_message := 'Report not found';
                RETURN;
        END;

        -- Execute report without pagination for export
        ExecuteDynamicReport(
            p_menu_id => p_menu_id,
            p_parameters => p_parameters,
            p_user_id => p_user_id,
            p_page_number => 1,
            p_page_size => 999999,
            p_sort_column => NULL,
            p_sort_direction => 'ASC',
            p_cursor => v_cursor,
            p_total_count => v_total_count,
            p_error_message => p_error_message
        );

        IF p_error_message IS NOT NULL THEN
            RETURN;
        END IF;

        -- Generate file name
        p_file_name := v_report_name || '_' || TO_CHAR(SYSDATE, 'YYYYMMDD_HH24MISS') || '.' ||
                       LOWER(p_export_format);

        -- Note: Actual export to different formats would be handled in application layer
        p_file_content := EMPTY_BLOB();

    EXCEPTION
        WHEN OTHERS THEN
            p_error_message := 'Export error: ' || SQLERRM;
    END ExportReportData;

    -- Save user preferences
    PROCEDURE SaveUserPreference(
        p_user_id IN NVARCHAR2,
        p_menu_id IN NUMBER,
        p_column_order IN CLOB,
        p_column_widths IN CLOB,
        p_filters IN CLOB,
        p_page_size IN NUMBER
    ) AS
    BEGIN
        MERGE INTO CPOINT_USER_RPT_PREFERENCE up
        USING (SELECT p_user_id as user_id, p_menu_id as menu_id FROM DUAL) src
        ON (up.user_id = src.user_id AND up.menu_id = src.menu_id)
        WHEN MATCHED THEN
            UPDATE SET
                column_order = p_column_order,
                column_widths = p_column_widths,
                filters = p_filters,
                page_size = p_page_size,
                last_accessed = SYSDATE
        WHEN NOT MATCHED THEN
            INSERT (user_id, menu_id, column_order, column_widths, filters, page_size, last_accessed)
            VALUES (p_user_id, p_menu_id, p_column_order, p_column_widths, p_filters, p_page_size, SYSDATE);

        COMMIT;
    EXCEPTION
        WHEN OTHERS THEN
            RAISE;
    END SaveUserPreference;

    -- Get user preferences
    PROCEDURE GetUserPreference(
        p_user_id IN NVARCHAR2,
        p_menu_id IN NUMBER,
        p_cursor OUT ref_cursor
    ) AS
    BEGIN
        OPEN p_cursor FOR
        SELECT
            user_id,
            menu_id,
            column_order,
            column_widths,
            filters,
            page_size,
            last_accessed
        FROM CPOINT_USER_RPT_PREFERENCE
        WHERE user_id = p_user_id
        AND menu_id = p_menu_id;
    END GetUserPreference;

    -- Log report execution (public version)
    PROCEDURE LogReportExecution(
        p_menu_id IN NUMBER,
        p_user_id IN NVARCHAR2,
        p_parameters IN CLOB,
        p_row_count IN NUMBER,
        p_execution_time IN NUMBER,
        p_status IN NVARCHAR2,
        p_error_message IN CLOB DEFAULT NULL,
        p_ip_address IN NVARCHAR2 DEFAULT NULL,
        p_session_id IN NVARCHAR2 DEFAULT NULL
    ) AS
    BEGIN
        LogReportExecutionHelper(
            p_menu_id, p_user_id, p_parameters, p_row_count,
            p_execution_time, p_status, p_error_message,
            p_ip_address, p_session_id
        );
    END LogReportExecution;

END PKG_DYNAMIC_REPORT;
/
