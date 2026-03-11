CREATE OR REPLACE PACKAGE CP_ADMIN
IS
  --***************************************************************************************************
  -----------------------------------------------------------------------------------------------------
  --***************************************************************************************************
  -- Creator           : Atikur Rahaman
  -- Designation       : SO
  -- Creation Date     : 05/05/2023
  -- Purpose           : Control Center Application
  -- Modification Date :

  -----------------------------------------------------------------------------------------------------
  --************************  CONSTANT DEFINITION *****************************************************
  -----------------------------------------------------------------------------------------------------

  c_auth_status_authorized            CONSTANT cp_npsb_document_information.auth_status_id%TYPE := 'A';
  c_auth_status_unauthorized          CONSTANT cp_npsb_document_information.auth_status_id%TYPE := 'U';
  c_auth_status_declined              CONSTANT cp_npsb_document_information.auth_status_id%TYPE := 'D'; 
  --c_auth_status_declined also Used as Delete status
  
  c_status_active                     CONSTANT cp_npsb_document_information.checked_flag%TYPE := 1;
  c_status_unactive                   CONSTANT cp_npsb_document_information.checked_flag%TYPE := 0;
  
  c_action_status_add                 CONSTANT cp_npsb_document_information.checked_flag%TYPE := 1;
  c_action_status_edt                 CONSTANT cp_npsb_document_information.checked_flag%TYPE := 2;
  c_action_status_del                 CONSTANT cp_npsb_document_information.checked_flag%TYPE := 3;
  c_action_status_auth                CONSTANT cp_npsb_document_information.checked_flag%TYPE := 4;
  
  
  c_auth_action_add                   CONSTANT cp_authorization_log.action_status%TYPE := 'ADD';
  c_auth_action_edt                   CONSTANT cp_authorization_log.action_status%TYPE := 'EDT';
  c_auth_action_add                   CONSTANT cp_authorization_log.action_status%TYPE := 'DEL';
  
  
  cp_post_auth_procedure              CONSTANT cp_authorization_log.action_status%TYPE := 'P';
  cp_before_auth_procedure            CONSTANT cp_authorization_log.action_status%TYPE := 'B';
  cp_delete_auth_procedure            CONSTANT cp_authorization_log.action_status%TYPE := 'D';
  cp_edit_auth_procedure              CONSTANT cp_authorization_log.action_status%TYPE := 'E';
  cp_disable_auth_procedure           CONSTANT cp_authorization_log.action_status%TYPE := 'D';
 -----------------------------------------------------------------------------------------------------
 --************************  CONSTANT DEFINITION *****************************************************
 -----------------------------------------------------------------------------------------------------   
 TYPE user_access_type IS RECORD(
    user_id                      "AspNetUsers"."Id"%TYPE,
    menu_id                     cp_menu_master.menu_id%TYPE,
    menu_title                  cp_menu_master.menu_title%TYPE,
    parent_menu_id              cp_menu_master.menu_id%TYPE,
    parent_menu_name            cp_menu_master.menu_title%TYPE
    );

 TYPE user_access_tab IS TABLE OF user_access_type;
 -------------------------------------------------------------------------------------------------------
 PROCEDURE get_Department_info(pid      IN cp_department_info.id%TYPE,
                               pname    IN cp_department_info.department_name %TYPE,
                               presult_set_cur OUT SYS_REFCURSOR);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE get_menu_list_by_role(pmodule_id     IN cp_application_roles.module_id%TYPE,
                                 prole_id   IN cp_application_roles.role_id%TYPE,
                                 presult_set_cur OUT SYS_REFCURSOR);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE create_update_department_info(pid              IN cp_department_info.id%TYPE,
                                          pdepartment_name IN cp_department_info.department_name%TYPE,
                                          pshort_name      IN cp_department_info.short_name%TYPE,
                                          pemail           IN cp_department_info.email%TYPE,
                                          pauth_status_id  IN cp_department_info.auth_status_id%TYPE,
                                          pmake_by     IN cp_department_info.make_by%TYPE,
                                          pmake_dt     IN cp_department_info.make_dt%TYPE,
                                          pauth_1st_by IN cp_department_info.auth_1st_by%TYPE,
                                          pauth_1st_dt IN cp_department_info.auth_1st_dt%TYPE,
                                          pauth_2nd_by IN cp_department_info.auth_2nd_by%TYPE,
                                          pauth_2nd_dt IN cp_department_info.auth_2nd_dt%TYPE,
                                          presult      OUT ROWID,
                                          pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                                          perrmsg      OUT cp_menu_master.menu_title%TYPE);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE delete_department_info(pid              IN cp_department_info.id%TYPE,
                                  pdepartment_name IN cp_department_info.department_name%TYPE,
                                  pmake_by         IN cp_department_info.make_by%TYPE,                                               
                                  presult      OUT cp_menu_master.menu_id%TYPE,
                                  pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                                  perrmsg      OUT cp_menu_master.menu_title%TYPE);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE get_designation_info(pid      IN cp_employee_designation.id%TYPE,
                                pname    IN cp_employee_designation.designation_name %TYPE,
                                presult_set_cur OUT SYS_REFCURSOR);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE create_update_designation_info(pid               IN cp_employee_designation.id%TYPE,
                                          pdesignation_name IN cp_employee_designation.designation_name%TYPE,
                                          pshort_name       IN cp_employee_designation.short_name%TYPE,
                                          pgrade            IN cp_employee_designation.grade%TYPE,
                                          pauth_status_id   IN cp_employee_designation.auth_status_id%TYPE,
                                          pmake_by     IN cp_employee_designation.make_by%TYPE,
                                          pmake_dt     IN cp_employee_designation.make_dt%TYPE,
                                          pauth_1st_by IN cp_employee_designation.auth_1st_by%TYPE,
                                          pauth_1st_dt IN cp_employee_designation.auth_1st_dt%TYPE,
                                          pauth_2nd_by IN cp_employee_designation.auth_2nd_by%TYPE,
                                          pauth_2nd_dt IN cp_employee_designation.auth_2nd_dt%TYPE,
                                          presult      OUT cp_menu_master.menu_id%TYPE,
                                          pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                                          perrmsg      OUT cp_menu_master.menu_title%TYPE);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE delete_designation_info(pid              IN cp_employee_designation.id%TYPE,
                                   pdesignation_name IN cp_employee_designation.designation_name%TYPE,                                       
                                   pmake_by           IN cp_employee_designation.make_by%TYPE,
                                   presult      OUT cp_menu_master.menu_id%TYPE,
                                   pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                                   perrmsg      OUT cp_menu_master.menu_title%TYPE);
 -------------------------------------------------------------------------------------------------------
  PROCEDURE get_branch_info(pbranch_id      IN cp_branch_info.branch_id%TYPE,
                            pbranch_name    IN cp_branch_info.branch_name%TYPE,
                            presult_set_cur OUT SYS_REFCURSOR);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE create_update_branch_info(pbranch_id              IN cp_branch_info.branch_id%TYPE,
                                     pbranch_name            IN cp_branch_info.branch_name%TYPE,
                                     pbranch_short_name      IN cp_branch_info.branch_short_name%TYPE,
                                     pbranch_open_dt         IN cp_branch_info.branch_open_dt%TYPE,
                                     pbranch_closed_flag     IN cp_branch_info.branch_closed_flag%TYPE,
                                     pbranch_closed_dt IN cp_branch_info.branch_closed_dt%TYPE,
                                     paddress1         IN cp_branch_info.address1%TYPE,
                                     paddress2         IN cp_branch_info.address2%TYPE,
                                     pthana_id         IN cp_branch_info.thana_id%TYPE,
                                     pcity_id          IN cp_branch_info.city_id%TYPE,
                                     pdistrict_id      IN cp_branch_info.district_id%TYPE,
                                     pstate_id         IN cp_branch_info.state_id%TYPE,
                                     pcountry_id       IN cp_branch_info.country_id%TYPE,
                                     pzip_code         IN cp_branch_info.zip_code%TYPE,
                                     pmobile_no        IN cp_branch_info.mobile_no%TYPE,
                                     pphone_no         IN cp_branch_info.phone_no%TYPE,
                                     pfax              IN cp_branch_info.fax%TYPE,
                                     pemail            IN cp_branch_info.email%TYPE,
                                     pauth_status_id   IN cp_branch_info.auth_status_id%TYPE,
                                     pmake_by     IN cp_branch_info.make_by%TYPE,
                                     pmake_dt     IN cp_branch_info.make_dt%TYPE,
                                     pauth_1st_by IN cp_branch_info.auth_1st_by%TYPE,
                                     pauth_1st_dt IN cp_branch_info.auth_1st_dt%TYPE,
                                     pauth_2nd_by IN cp_branch_info.auth_2nd_by%TYPE,
                                     pauth_2nd_dt IN cp_branch_info.auth_2nd_dt%TYPE,
                                     presult      OUT cp_menu_master.menu_id%TYPE,
                                     pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                                     perrmsg      OUT cp_menu_master.menu_title%TYPE);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE delete_branch_info(pbranch_id    IN cp_branch_info.branch_id%TYPE,
                              pbranch_name  IN cp_branch_info.branch_name%TYPE,
                              pmake_by      IN cp_branch_info.make_by%TYPE,                                        
                              presult      OUT cp_menu_master.menu_id%TYPE,
                              pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                              perrmsg      OUT cp_menu_master.menu_title%TYPE);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE get_module_info(pmodule_id      IN cp_module_info.module_id%TYPE,
                           pmodule_name    IN cp_module_info.module_name%TYPE,
                           presult_set_cur OUT SYS_REFCURSOR);
 -------------------------------------------------------------------------------------------------------  
 PROCEDURE create_update_module_info(pmodule_id            IN cp_module_info.module_id%TYPE,
                                     pmodule_name          IN cp_module_info.module_name%TYPE,
                                     pmodule_short_name    IN cp_module_info.module_short_name%TYPE,
                                     pmodule_ui_ip         IN cp_module_info.module_ui_ip%TYPE,
                                     pmodule_api_ip        IN cp_module_info.module_api_ip%TYPE,
                                     pmodule_nevigation_link     IN cp_module_info.module_nevigation_link%TYPE,
                                     pmodule_user_id       IN cp_module_info.module_user_id%TYPE,
                                     pmodule_password      IN cp_module_info.module_password%TYPE,
                                     pmodule_order         IN cp_module_info.module_order%TYPE,
                                     pmodule_image         IN cp_module_info.module_image%TYPE,
                                     pmodule_color_class   IN cp_module_info.module_color_class%TYPE,
                                     pmodule_font_awesome  IN cp_module_info.module_font_awesome%TYPE,
                                     pmodule_i_class       IN cp_module_info.module_i_class%TYPE,                                        
                                     pauth_status_id   IN cp_module_info.auth_status_id%TYPE,
                                     pmake_by     IN cp_module_info.make_by%TYPE,
                                     pmake_dt     IN cp_module_info.make_dt%TYPE,
                                     pauth_1st_by IN cp_module_info.auth_1st_by%TYPE,
                                     pauth_1st_dt IN cp_module_info.auth_1st_dt%TYPE,
                                     pauth_2nd_by IN cp_module_info.auth_2nd_by%TYPE,
                                     pauth_2nd_dt IN cp_module_info.auth_2nd_dt%TYPE,
                                     presult      OUT cp_module_info.module_id%TYPE,
                                     pstatuscode  OUT cp_module_info.module_id%TYPE,
                                     perrmsg      OUT cp_module_info.module_name%TYPE);
 -------------------------------------------------------------------------------------------------------                              
 PROCEDURE delete_module_info(pmodule_id    IN cp_branch_info.branch_id%TYPE,
                              pmodule_name  IN cp_branch_info.branch_name%TYPE,  
                              pmake_by      IN cp_branch_info.make_by%TYPE,                                     
                              presult      OUT cp_module_info.module_id%TYPE,
                              pstatuscode  OUT cp_module_info.module_id%TYPE,
                              perrmsg      OUT cp_module_info.module_name%TYPE);                             
 -------------------------------------------------------------------------------------------------------
 PROCEDURE create_update_upload_document_config(pmodule_id  IN cp_document_upload_config.module_id%TYPE,
                                                  pftp_location   IN   cp_document_upload_config.ftp_location%TYPE,
                                                  pftp_folder_nm  IN   cp_document_upload_config.ftp_folder_nm%TYPE,
                                                  psave_filepath  IN cp_document_upload_config.save_filepath%TYPE,
                                                  pftp_user_nm  IN cp_document_upload_config.ftp_user_nm%TYPE,
                                                  pftp_password IN cp_document_upload_config.ftp_password%TYPE,
                                                  pencrypt_flag IN cp_document_upload_config.encrypt_flag%TYPE,
                                                  plocal_decrypt_filepath  IN cp_document_upload_config.local_decrypt_filepath%TYPE,
                                                  plocal_filepath   IN cp_document_upload_config.local_filepath%TYPE,
                                                  pftp_flag         IN cp_document_upload_config.ftp_flag%TYPE,      
                                                  pauth_status_id   IN cp_document_upload_config.auth_status_id%TYPE,
                                                  pmake_by     IN cp_document_upload_config.make_by%TYPE,
                                                  pmake_dt     IN cp_document_upload_config.make_dt%TYPE,
                                                  pauth_1st_by IN cp_document_upload_config.auth_1st_by%TYPE,
                                                  pauth_1st_dt IN cp_document_upload_config.auth_1st_dt%TYPE,
                                                  pauth_2nd_by IN cp_document_upload_config.auth_2nd_by%TYPE,
                                                  pauth_2nd_dt IN cp_document_upload_config.auth_2nd_dt%TYPE,
                                                  presult      OUT cp_document_upload_config.module_id%TYPE,
                                                  pstatuscode  OUT cp_document_upload_config.module_id%TYPE,
                                                  perrmsg      OUT cp_document_upload_config.module_id%TYPE
                                                  );
 -------------------------------------------------------------------------------------------------------
 PROCEDURE get_document_upload_configuration(pmodule_id      IN cp_document_upload_config.module_id%TYPE,
                                             presult_set_cur OUT SYS_REFCURSOR);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE create_application_roles(prole_id           IN cp_application_roles.role_id%TYPE,
                                     pmodule_id        IN cp_application_roles.module_id%TYPE,
                                     prole_name        IN cp_application_roles.role_name%TYPE,
                                     papi_access_role  IN cp_application_roles.api_access_role%TYPE,                                    
                                     pauth_status_id   IN cp_application_roles.auth_status_id%TYPE,
                                     pmake_by     IN cp_application_roles.make_by%TYPE,
                                     pmake_dt     IN cp_application_roles.make_dt%TYPE,
                                     pauth_1st_by IN cp_application_roles.auth_1st_by%TYPE,
                                     pauth_1st_dt IN cp_application_roles.auth_1st_dt%TYPE,
                                     pauth_2nd_by IN cp_application_roles.auth_2nd_by%TYPE,
                                     pauth_2nd_dt IN cp_application_roles.auth_2nd_dt%TYPE,
                                     presult      OUT cp_application_roles.role_name%TYPE,
                                     pstatuscode  OUT cp_application_roles.role_name%TYPE,
                                     perrmsg      OUT cp_application_roles.role_name%TYPE
                                    );
 -------------------------------------------------------------------------------------------------------
 PROCEDURE get_application_roles_list(pmodule_id      IN cp_application_roles.module_id%TYPE,
                                       puser_id        IN cp_application_roles.module_id%TYPE,
                                       presult_set_cur OUT SYS_REFCURSOR);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE find_userid_by_name_id(puser_id   IN "AspNetUsers"."Id"%TYPE,
                                  presult    OUT "AspNetUsers"."Id"%TYPE,
                                  perrmsg    OUT nvarchar2);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE assign_department_to_user(pid               IN cp_user_department.id%TYPE,
                                      puser_id          IN "AspNetUsers"."Id"%TYPE,
                                      pdepartment_id    IN cp_employee_designation.id%TYPE,
                                      pauth_status_id   IN cp_user_department.auth_status_id%TYPE,
                                      pmake_by     IN cp_user_department.make_by%TYPE,
                                      pmake_dt     IN cp_user_department.make_dt%TYPE,
                                      pauth_1st_by IN cp_user_department.auth_1st_by%TYPE,
                                      pauth_1st_dt IN cp_user_department.auth_1st_dt%TYPE,
                                      pauth_2nd_by IN cp_user_department.auth_2nd_by%TYPE,
                                      pauth_2nd_dt IN cp_user_department.auth_2nd_dt%TYPE,
                                      presult      OUT cp_user_department.id%TYPE,
                                      pstatuscode  OUT cp_user_department.id%TYPE,
                                      perrmsg      OUT cp_department_info.department_name%TYPE
                                     );
 -------------------------------------------------------------------------------------------------------
 PROCEDURE assign_designation_to_user(pid               IN cp_user_designation.id%TYPE,
                                      puser_id         IN "AspNetUsers"."Id"%TYPE,
                                      pdesignation_id   IN cp_user_designation.id%TYPE,
                                      pauth_status_id   IN cp_user_designation.auth_status_id%TYPE,
                                      pmake_by     IN cp_user_designation.make_by%TYPE,
                                      pmake_dt     IN cp_user_designation.make_dt%TYPE,
                                      pauth_1st_by IN cp_user_designation.auth_1st_by%TYPE,
                                      pauth_1st_dt IN cp_user_designation.auth_1st_dt%TYPE,
                                      pauth_2nd_by IN cp_user_designation.auth_2nd_by%TYPE,
                                      pauth_2nd_dt IN cp_user_designation.auth_2nd_dt%TYPE,
                                      presult      OUT cp_user_designation.id%TYPE,
                                      pstatuscode  OUT cp_user_designation.id%TYPE,
                                      perrmsg      OUT cp_employee_designation.designation_name%TYPE
                                     );
 -------------------------------------------------------------------------------------------------------
 PROCEDURE assign_module_to_user(pid               IN cp_user_module.permission_id%TYPE,
                                 puser_id          IN "AspNetUsers"."Id"%TYPE,
                                 pmodule_id        IN cp_module_info.module_id%TYPE,
                                 prole_id          IN cp_user_module.role_id%TYPE,
                                 pauth_status_id   IN cp_user_module.auth_status_id%TYPE,
                                 plast_action      IN NVARCHAR2,
                                 pmake_by     IN cp_user_module.make_by%TYPE,
                                 pmake_dt     IN cp_user_module.make_dt%TYPE,
                                 pauth_1st_by IN cp_user_module.auth_1st_by%TYPE,
                                 pauth_1st_dt IN cp_user_module.auth_1st_dt%TYPE,
                                 pauth_2nd_by IN cp_user_module.auth_2nd_by%TYPE,
                                 pauth_2nd_dt IN cp_user_module.auth_2nd_dt%TYPE,
                                 presult      OUT cp_user_module.permission_id%TYPE,
                                 pstatuscode  OUT cp_user_module.permission_id%TYPE,
                                 perrmsg      OUT cp_module_info.module_name%TYPE
                                );
 -------------------------------------------------------------------------------------------------------  
  PROCEDURE assign_branch_to_user(pid               IN cp_user_branch.id%TYPE,
                                  puser_id          IN "AspNetUsers"."Id"%TYPE,
                                  pbranch_id        IN cp_branch_info.branch_id%TYPE,
                                  pauth_status_id   IN cp_user_branch.auth_status_id%TYPE,
                                  pmake_by          IN cp_user_branch.make_by%TYPE,
                                  pmake_dt          IN cp_user_branch.make_dt%TYPE,
                                  pauth_1st_by      IN cp_user_branch.auth_1st_by%TYPE,
                                  pauth_1st_dt      IN cp_user_branch.auth_1st_dt%TYPE,
                                  pauth_2nd_by      IN cp_user_branch.auth_2nd_by%TYPE,
                                  pauth_2nd_dt      IN cp_user_branch.auth_2nd_dt%TYPE,
                                  presult           OUT cp_user_branch.id%TYPE,
                                  pstatuscode       OUT cp_user_branch.id%TYPE,
                                  perrmsg           OUT cp_module_info.module_name%TYPE
                                 );
 -------------------------------------------------------------------------------------------------------  
 PROCEDURE grant_menu_to_user(pgrant_id         IN cp_user_grant_menu.grant_id%TYPE,
                              pgrant_type       IN cp_user_grant_menu_history.grant_type%TYPE,
                              puser_id          IN "AspNetUsers"."Id"%TYPE,
                              pmenu_id          IN cp_menu_master.menu_id%TYPE,
                              pactive           IN cp_user_grant_menu.active%TYPE,
                              pauth_status_id   IN cp_user_grant_menu.auth_status_id%TYPE,
                              pmake_by          IN cp_user_grant_menu.make_by%TYPE,
                              pmake_dt          IN cp_user_grant_menu.make_dt%TYPE,
                              pauth_1st_by      IN cp_user_grant_menu.auth_1st_by%TYPE,
                              pauth_1st_dt      IN cp_user_grant_menu.auth_1st_dt%TYPE,
                              pauth_2nd_by      IN cp_user_grant_menu.auth_2nd_by%TYPE,
                              pauth_2nd_dt      IN cp_user_grant_menu.auth_2nd_dt%TYPE,
                              perrmsg           OUT cp_menu_master.menu_title%TYPE,
                              pstatuscode       OUT cp_user_grant_menu.grant_id%TYPE,                              
                              presult           OUT cp_user_grant_menu.grant_id%TYPE
                              );
 -------------------------------------------------------------------------------------------------------
 PROCEDURE grant_menu_to_user_d(paction_status IN NVARCHAR2,
                               pmake_by       IN NVARCHAR2,
                               pmake_dt       IN DATE,
                               pauth_1st_by   IN NVARCHAR2,
                               pauth_1st_dt   IN DATE,
                               prowid         IN ROWID,
                               pstatuscode    OUT NVARCHAR2,                              
                               perrmsg        OUT NVARCHAR2);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE get_module_by_user(puser_id      IN cp_user_module.user_id%TYPE,
                              presult_set_cur OUT SYS_REFCURSOR);
 -------------------------------------------------------------------------------------------------------                          
 PROCEDURE get_menu_by_user(puser_id      IN cp_user_module.user_id%TYPE,
                            pmodule_id    IN cp_user_module.module_id%TYPE,
                            presult_set_cur OUT SYS_REFCURSOR);
 -------------------------------------------------------------------------------------------------------                          
 PROCEDURE get_user_department(pid      IN cp_user_department.id%TYPE,
                               puser_id IN cp_user_department.user_id %TYPE,
                               presult_set_cur OUT SYS_REFCURSOR);
 --------------------------------------------------------------------------------------------------------    
 PROCEDURE get_user_designation(pid      IN cp_user_designation.id%TYPE,
                                puser_id IN cp_user_designation.user_id %TYPE,
                                presult_set_cur OUT SYS_REFCURSOR);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE get_user_branch_info(pid      IN cp_branch_info.branch_id%TYPE,
                                puser_id IN cp_user_branch.user_id %TYPE,
                                presult_set_cur OUT SYS_REFCURSOR);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE unlock_user(puser_id     IN "AspNetUsers"."UserName"%TYPE,
                       pmake_by     IN "AspNetUsers"."MakeBy"%TYPE,                                       
                       presult      OUT cp_menu_master.menu_id%TYPE,
                       pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                       perrmsg      OUT cp_menu_master.menu_title%TYPE);
-------------------------------------------------------------------------------------------------------
  PROCEDURE grant_menu_to_role(pgrant_id         IN cp_role_grant_menu.grant_id%TYPE,
                               pgrant_type       IN cp_role_grant_menu_history.grant_type%TYPE,
                               prole_id          IN cp_role_grant_menu.role_id%TYPE,
                               pmodule_id        IN cp_role_grant_menu.module_id%TYPE,
                               pmenu_id          IN cp_role_grant_menu.menu_id%TYPE,
                               pactive           IN cp_role_grant_menu.active%TYPE,
                               pauth_status_id   IN cp_role_grant_menu.auth_status_id%TYPE,
                               pmake_by          IN cp_role_grant_menu.make_by%TYPE,
                               pmake_dt          IN cp_role_grant_menu.make_dt%TYPE,
                               pauth_1st_by      IN cp_role_grant_menu.auth_1st_by%TYPE,
                               pauth_1st_dt      IN cp_role_grant_menu.auth_1st_dt%TYPE,
                               pauth_2nd_by      IN cp_role_grant_menu.auth_2nd_by%TYPE,
                               pauth_2nd_dt      IN cp_role_grant_menu.auth_2nd_dt%TYPE,
                               perrmsg           OUT cp_role_grant_menu.grant_id%TYPE,
                               pstatuscode       OUT cp_role_grant_menu.grant_id%TYPE,                              
                               presult           OUT cp_role_grant_menu.grant_id%TYPE
                               );
 -------------------------------------------------------------------------------------------------------
 PROCEDURE grant_menu_to_role_d(paction_status IN NVARCHAR2,
                                pmake_by       IN NVARCHAR2,
                                pmake_dt       IN DATE,
                                pauth_1st_by   IN NVARCHAR2,
                                pauth_1st_dt   IN DATE,
                                prowid         IN ROWID,
                                pstatuscode    OUT NVARCHAR2,                              
                                perrmsg        OUT NVARCHAR2);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE grant_menu_to_role_hist(phist_id          IN cp_role_grant_menu_history.hist_id%TYPE,
                                    pgrant_type       IN cp_role_grant_menu_history.grant_type%TYPE,
                                    pgrant_id         IN cp_role_grant_menu_history.grant_id%TYPE,
                                    prole_id          IN cp_role_grant_menu_history.role_id%TYPE,
                                    pmodule_id        IN cp_role_grant_menu_history.module_id%TYPE,
                                    pmenu_id          IN cp_role_grant_menu_history.menu_id%TYPE,
                                    pactive           IN cp_role_grant_menu_history.active%TYPE,
                                    pauth_status_id   IN cp_role_grant_menu_history.auth_status_id%TYPE,
                                    pmake_by          IN cp_role_grant_menu_history.make_by%TYPE,
                                    pmake_dt          IN cp_role_grant_menu_history.make_dt%TYPE,
                                    pauth_by          IN cp_role_grant_menu_history.auth_by%TYPE,
                                    pauth_dt          IN cp_role_grant_menu_history.auth_dt%TYPE,
                                    premarks          IN cp_role_grant_menu_history.remarks%TYPE
                                    );
 -------------------------------------------------------------------------------------------------------
 PROCEDURE grant_menu_to_user_hist(phist_id          IN cp_user_grant_menu_history.hist_id%TYPE,
                                   pgrant_type       IN cp_user_grant_menu_history.grant_type%TYPE,
                                   pgrant_id         IN cp_user_grant_menu.grant_id%TYPE,
                                   puser_id          IN "AspNetUsers"."Id"%TYPE,
                                   pmenu_id          IN cp_menu_master.menu_id%TYPE,
                                   pactive           IN cp_user_grant_menu.active%TYPE,
                                   pauth_status_id   IN cp_user_grant_menu_history.auth_status_id%TYPE,
                                   pmake_by          IN cp_user_grant_menu_history.make_by%TYPE,
                                   pmake_dt          IN cp_user_grant_menu_history.make_dt%TYPE,
                                   pauth_by          IN cp_user_grant_menu_history.auth_by%TYPE,
                                   pauth_dt          IN cp_user_grant_menu_history.auth_dt%TYPE,
                                   premarks          IN cp_user_grant_menu_history.remarks%TYPE);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE create_api_access_history(pid          IN cp_api_access_history.id%TYPE,
                                     puser_name   IN cp_api_access_history.user_name%TYPE,
                                     pmodule_id    IN cp_api_access_history.module_id%TYPE,
                                     pmachine_id  IN cp_api_access_history.machine_id%TYPE,
                                     plocal_ip    IN cp_api_access_history.local_ip%TYPE,
                                     plocal_port  IN cp_api_access_history.local_port%TYPE,
                                     premote_ip   IN cp_api_access_history.remote_ip%TYPE,
                                     premote_port  IN cp_api_access_history.remote_port%TYPE,
                                     pbrowser_details IN cp_api_access_history.browser_details%TYPE,
                                     pquery_string IN cp_api_access_history.query_string%TYPE,                                 
                                     ppath_base    IN cp_api_access_history.path_base%TYPE,
                                     ppath         IN cp_api_access_history.path%TYPE,
                                     pmethod       IN cp_api_access_history.method%TYPE,
                                     phost         IN cp_api_access_history.host%TYPE,
                                     pstatus_code  IN cp_api_access_history.status_code%TYPE,
                                     pstatus_message IN cp_api_access_history.status_message%TYPE,
                                     pmake_dt        IN cp_api_access_history.make_dt%TYPE,
                                     perrmsg         OUT cp_api_access_history.query_string%TYPE,
                                     pstatuscode     OUT cp_api_access_history.status_code%TYPE,
                                     presult         OUT cp_api_access_history.id%TYPE);
 --------------------------------------------------------------------------------------------------------
 PROCEDURE get_api_access_histor(puser_name      IN cp_api_access_history.user_name%TYPE,
                                 presult_set_cur OUT SYS_REFCURSOR);
 --------------------------------------------------------------------------------------------------------
 PROCEDURE get_menu_master_info(pmenu_id      IN cp_menu_master.menu_id%TYPE,
                                pmenu_title   IN cp_menu_master.menu_title%TYPE,
                                presult_set_cur OUT SYS_REFCURSOR);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE create_update_menu_master_info(pmodule_id        IN cp_menu_master.module_id%TYPE,
                                          pmenu_id          IN cp_menu_master.menu_id%TYPE,
                                          pmenu_title       IN cp_menu_master.menu_title%TYPE,
                                          pparent_menu_id   IN cp_menu_master.parent_menu_id%TYPE,
                                          pnavigate_url     IN cp_menu_master.navigate_url%TYPE,
                                          pmenu_icon        IN cp_menu_master.menu_icon%TYPE,
                                          pmenu_image_url   IN cp_menu_master.menu_image_url%TYPE,
                                          pmenu_order       IN cp_menu_master.menu_order%TYPE,                                 
                                          pauth_status_id   IN cp_menu_master.auth_status_id%TYPE,
                                          pmake_by     IN cp_menu_master.make_by%TYPE,
                                          pmake_dt     IN cp_menu_master.make_dt%TYPE,
                                          pauth_1st_by IN cp_menu_master.auth_1st_by%TYPE,
                                          pauth_1st_dt IN cp_menu_master.auth_1st_dt%TYPE,
                                          pauth_2nd_by IN cp_menu_master.auth_2nd_by%TYPE,
                                          pauth_2nd_dt IN cp_menu_master.auth_2nd_dt%TYPE,
                                          presult      OUT cp_menu_master.menu_id%TYPE,
                                          pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                                          perrmsg      OUT cp_menu_master.menu_title%TYPE);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE delete_menu_master_info(pmenu_id     IN cp_menu_master.menu_id%TYPE,
                                   pmenu_title  IN cp_menu_master.menu_title%TYPE,
                                   pmake_by  IN cp_menu_master.make_by%TYPE,                                       
                                   presult      OUT cp_menu_master.module_id%TYPE,
                                   pstatuscode  OUT cp_menu_master.module_id%TYPE,
                                   perrmsg      OUT cp_menu_master.menu_title%TYPE);
 -------------------------------------------------------------------------------------------------------
 PROCEDURE get_user_menu(puser_id     IN cp_user_module.user_id%TYPE,
                         pmodule_id   IN cp_user_module.module_id%TYPE,
                         perrmsg      OUT cp_menu_master.menu_title%TYPE,
                         presult_set_cur  OUT SYS_REFCURSOR);
 --------------------------------------------------------------------------------------------------------
 PROCEDURE get_unassigned_menu_list(puser_id     IN cp_user_module.user_id%TYPE,
                                   pmodule_id   IN cp_user_module.module_id%TYPE,
                                   perrmsg      OUT cp_menu_master.menu_title%TYPE,
                                   presult_set_cur  OUT SYS_REFCURSOR);
 --------------------------------------------------------------------------------------------------------
 PROCEDURE get_unassigned_menu_list_to_role(prole_id     IN cp_application_roles.role_id%TYPE,
                                            pmodule_id   IN cp_user_module.module_id%TYPE,
                                            perrmsg      OUT cp_menu_master.menu_title%TYPE,
                                            presult_set_cur  OUT SYS_REFCURSOR);
 --------------------------------------------------------------------------------------------------------
 PROCEDURE get_users_profile_info(puser_id      IN cp_users_profile.user_id%TYPE,
                                  presult_set_cur OUT SYS_REFCURSOR);
 --------------------------------------------------------------------------------------------------------
 PROCEDURE create_update_profile_info(puser_id            IN cp_users_profile.user_id%TYPE,
                                      ppermanent_address  IN cp_users_profile.permanent_address%TYPE,
                                      ppresent_address    IN cp_users_profile.present_address%TYPE,
                                      pphone_number     IN cp_users_profile.phone_number%TYPE,
                                      pfathers_name     IN cp_users_profile.fathers_name%TYPE,
                                      pmothers_name     IN cp_users_profile.mothers_name%TYPE,
                                      pspouse_name      IN cp_users_profile.spouse_name%TYPE,
                                      pemergency_contact_number  IN cp_users_profile.emergency_contact_number%TYPE,
                                      pblood_group      IN cp_users_profile.blood_group%TYPE,
                                      pnid              IN cp_users_profile.nid%TYPE,
                                      pemployee_id      IN cp_users_profile.employee_id%TYPE,                                    
                                      pauth_status_id   IN cp_users_profile.auth_status_id%TYPE,
                                      pmake_by     IN cp_users_profile.make_by%TYPE,
                                      pmake_dt     IN cp_users_profile.make_dt%TYPE,
                                      pauth_1st_by IN cp_users_profile.auth_1st_by%TYPE,
                                      pauth_1st_dt IN cp_users_profile.auth_1st_dt%TYPE,
                                      pauth_2nd_by IN cp_users_profile.auth_2nd_by%TYPE,
                                      pauth_2nd_dt IN cp_users_profile.auth_2nd_dt%TYPE,
                                      presult      OUT cp_users_profile.user_id%TYPE,
                                      pstatuscode  OUT cp_users_profile.user_id%TYPE,
                                      perrmsg      OUT cp_users_profile.user_id%TYPE
                                      );
 --------------------------------------------------------------------------------------------------------
 PROCEDURE update_profile_image(pimage_queue_id    IN cp_users_profile.profile_image_queue_id%TYPE,
                               puser_id     IN cp_users_profile.user_id%TYPE,
                               pmake_by     IN cp_users_profile.make_by%TYPE,
                               pmake_dt     IN cp_users_profile.make_dt%TYPE,
                               presult      OUT cp_users_profile.user_id%TYPE,
                               pstatuscode  OUT cp_users_profile.user_id%TYPE,
                               perrmsg      OUT cp_users_profile.user_id%TYPE
                              );
 --------------------------------------------------------------------------------------------------------
 PROCEDURE create_update_documnet_info(pmodule_id         IN cp_document_core_queue_reg.module_id%TYPE,
                                        pqueue_id          IN cp_document_core_queue_reg.queue_id%TYPE,
                                        psl_no             IN cp_document_core_queue_reg.sl_no%TYPE,
                                        premarks           IN cp_document_core_queue_reg.remarks%TYPE,
                                        pfile_navigate_url IN cp_document_core_queue_reg.file_navigate_url%TYPE,
                                        pfile_nm          IN cp_document_core_queue_reg.file_nm%TYPE,
                                        pfolder_location  IN cp_document_core_queue_reg.folder_location%TYPE,
                                        pstatus_id        IN cp_document_core_queue_reg.status_id%TYPE,
                                        pfile_guid        IN cp_document_core_queue_reg.file_guid%TYPE,  
                                        pftp_flag         IN cp_document_core_queue_reg.ftp_flag%TYPE,
                                        pencrypt_flag     IN cp_document_core_queue_reg.encrypt_flag%TYPE,                                                                                                      
                                        pauth_status_id   IN cp_document_core_queue_reg.auth_status_id%TYPE,
                                        pmake_by     IN cp_document_core_queue_reg.make_by%TYPE,
                                        pmake_dt     IN cp_document_core_queue_reg.make_dt%TYPE,
                                        pauth_1st_by IN cp_document_core_queue_reg.auth_1st_by%TYPE,
                                        pauth_1st_dt IN cp_document_core_queue_reg.auth_1st_dt%TYPE,
                                        pauth_2nd_by IN cp_document_core_queue_reg.auth_2nd_by%TYPE,
                                        pauth_2nd_dt IN cp_document_core_queue_reg.auth_2nd_dt%TYPE,
                                        presult      OUT cp_document_core_queue_reg.file_guid%TYPE,
                                        pstatuscode  OUT cp_document_core_queue_reg.file_guid%TYPE,
                                        perrmsg      OUT cp_document_core_queue_reg.file_guid%TYPE
                                      );
 --------------------------------------------------------------------------------------------------------
 PROCEDURE get_document_last_queue_id(presult    OUT cp_document_core_queue_reg.queue_id%TYPE);
 --------------------------------------------------------------------------------------------------------
 PROCEDURE get_document_list_by_queue_id(pqueue_id  IN cp_document_core_queue_reg.queue_id%TYPE,
                                         psl_no     IN cp_document_core_queue_reg.sl_no%TYPE,
                                         puser_id  IN cp_users_profile.user_id%TYPE,
                                         presult_set_cur OUT SYS_REFCURSOR);
 --------------------------------------------------------------------------------------------------------    
 PROCEDURE create_logged_user_token(puser_name        IN cp_logged_user_token.user_name%TYPE,
                                   pbrowser_details  IN cp_logged_user_token.browser_details%TYPE,
                                   plocal_ip         IN cp_logged_user_token.local_ip %TYPE,
                                   pjwt_token        IN cp_logged_user_token.jwt_token %TYPE,
                                   ptoken_request_no IN cp_logged_user_token.token_request_no%TYPE,
                                   presult      OUT cp_document_core_queue_reg.file_guid%TYPE,
                                   pstatuscode  OUT cp_document_core_queue_reg.file_guid%TYPE,
                                   perrmsg      OUT cp_document_core_queue_reg.file_guid%TYPE);
 --------------------------------------------------------------------------------------------------------
 PROCEDURE get_logged_user_token(puser_name         IN cp_logged_user_token.user_name%TYPE,
                                  pbrowser_details  IN cp_logged_user_token.browser_details%TYPE,
                                  plocal_ip         IN cp_logged_user_token.local_ip%TYPE,
                                  pjwt_token        IN cp_logged_user_token.jwt_token%TYPE,
                                  ptoken_request_no IN cp_logged_user_token.token_request_no%TYPE,
                                  presult_set_cur OUT SYS_REFCURSOR);
 -------------------------------------------------------------------------------------------------------- 
 PROCEDURE delete_logged_user_token(puser_name        IN cp_logged_user_token.user_name%TYPE,
                                    pbrowser_details  IN cp_logged_user_token.browser_details%TYPE,
                                    plocal_ip         IN cp_logged_user_token.local_ip %TYPE,
                                    pjwt_token        IN cp_logged_user_token.jwt_token %TYPE,
                                    ptoken_request_no IN cp_logged_user_token.token_request_no%TYPE,
                                    presult      OUT cp_document_core_queue_reg.file_guid%TYPE,
                                    pstatuscode  OUT cp_document_core_queue_reg.file_guid%TYPE,
                                    perrmsg      OUT cp_document_core_queue_reg.file_guid%TYPE);
 --------------------------------------------------------------------------------------------------------
 PROCEDURE create_authorization_log(pmodule_id        IN cp_authorization_log.module_id%TYPE,
                                    pqueue_id         IN cp_authorization_log.queue_id%TYPE,
                                    pmenu_id          IN cp_authorization_log.menu_id%TYPE,
                                    ptable_name       IN cp_authorization_log.table_name%TYPE,
                                    ptable_rowid      IN cp_authorization_log.table_rowid%TYPE,
                                    pcolumn_name      IN cp_authorization_log.column_name%TYPE,
                                    pdata_type        IN cp_authorization_log.data_type%TYPE,
                                    pold_value        IN cp_authorization_log.old_value%TYPE,
                                    pnew_value        IN cp_authorization_log.new_value%TYPE,
                                    paction_status    IN cp_authorization_log.action_status%TYPE,
                                    premarks          IN cp_authorization_log.remarks%TYPE,                                   
                                    pprimary_table_flag   IN cp_authorization_log.primary_table_flag%TYPE,
                                    plog_status       IN cp_authorization_log.log_status%TYPE,
                                    preason_decline   IN cp_authorization_log.reason_decline%TYPE,
                                    pmake_by     IN cp_authorization_log.make_by%TYPE,
                                    pmake_dt     IN cp_authorization_log.make_dt%TYPE,
                                    pauth_1st_by IN cp_authorization_log.auth_1st_by%TYPE,
                                    pauth_1st_dt IN cp_authorization_log.auth_1st_dt%TYPE,
                                    pauth_2nd_by IN cp_authorization_log.auth_2nd_by%TYPE,
                                    pauth_2nd_dt IN cp_authorization_log.auth_2nd_dt%TYPE,
                                    perrmsg      OUT cp_authorization_log.queue_id%TYPE,
                                    pstatuscode  OUT cp_authorization_log.queue_id%TYPE,
                                    presult      OUT cp_authorization_log.queue_id%TYPE
                                  );
 --------------------------------------------------------------------------------------------------------
  PROCEDURE get_rowid_by_table_name_column(p_table_name  IN NVARCHAR2,
                                           p_column_name IN NVARCHAR2,
                                           p_value       IN NVARCHAR2,
                                           presult       OUT ROWID,
                                           pstatuscode   OUT NVARCHAR2,
                                           perrmsg       NVARCHAR2
                                           );
 --------------------------------------------------------------------------------------------------------
 PROCEDURE get_table_data_by_table_name_column(p_table_name  IN NVARCHAR2,
                                               p_column_name IN NVARCHAR2,
                                               p_value       IN NVARCHAR2,
                                               presult_set_cur OUT SYS_REFCURSOR);
 --------------------------------------------------------------------------------------------------------
 FUNCTION user_access_in_application(puser_id        IN "AspNetUsers"."Id"%TYPE,
                                     pmodule_id     IN cp_module_info.module_id%TYPE)                             
 RETURN user_access_tab PIPELINED;
 --------------------------------------------------------------------------------------------------------
 PROCEDURE user_access_in_application(puser_id             IN "AspNetUsers"."Id"%TYPE,
                                      pmodule_id           IN cp_module_info.module_id%TYPE,
                                      presult_set_cur      OUT SYS_REFCURSOR);                                              
 --------------------------------------------------------------------------------------------------------
 PROCEDURE get_unauthorized_data_list(pmenu_id             IN cp_menu_master.menu_id%TYPE,
                                      pmodule_id           IN cp_module_info.module_id%TYPE,
                                      presult_set_cur OUT SYS_REFCURSOR);
 --------------------------------------------------------------------------------------------------------
 PROCEDURE get_unauthorize_data_by_queue_id(p_queue_id             IN cp_authorization_log.queue_id%TYPE,
                                            presult_set_cur OUT SYS_REFCURSOR);
 --------------------------------------------------------------------------------------------------------
 PROCEDURE authorization_decline_by_queue_id(pqueue_id              IN cp_authorization_log.queue_id%TYPE,
                                             puser_id               IN cp_authorization_log.make_by%TYPE, 
                                             plog_status            IN cp_authorization_log.log_status%TYPE,
                                             pdecline_reason        IN cp_authorization_log.reason_decline%TYPE,                                       
                                             presult      OUT cp_menu_master.menu_id%TYPE,
                                             pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                                             perrmsg      OUT cp_menu_master.menu_title%TYPE);
 --------------------------------------------------------------------------------------------------------
 PROCEDURE create_authorization_log_history(prowid            IN cp_authorization_log.table_rowid%TYPE,
                                             puser_id          IN cp_authorization_log.make_by%TYPE,
                                             puser_id2         IN cp_authorization_log.make_by%TYPE, 
                                             plog_status       IN cp_authorization_log.log_status%TYPE,
                                             pdecline_reason   IN cp_authorization_log.reason_decline%TYPE,                                       
                                             presult      OUT cp_menu_master.menu_id%TYPE,
                                             pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                                             perrmsg      OUT cp_menu_master.menu_title%TYPE);
 --------------------------------------------------------------------------------------------------------
 FUNCTION get_object_before_auth(ptable_name     IN NVARCHAR2,
                                  pprocedure_type IN NVARCHAR2,
                                  db_name         OUT NVARCHAR2) RETURN NVARCHAR2;
 --------------------------------------------------------------------------------------------------------

END CP_ADMIN;
/
CREATE OR REPLACE PACKAGE BODY CP_ADMIN

IS
  version_info CONSTANT VARCHAR2(1000) := 'Date : 2023-26-07 BY : ATIKUR RAHAMAN';
  --*****************************************************************
  -------------------------------------------------------------------
  --*****************************************************************
  -- Creator           : Atikur Rahaman
  -- Designation       : Senior Officer
  -- Creation Date     : 05/05/2023
  -- Purpose           : Control Center Application
  -- Modification Date :
--------------------------------------------------------------------------------------------------------
/*******************************************************************************************************
*                                                                                                      *
*                  Department Information Table - Insert, Update, Delte                                *
*                                                                                                      *
*******************************************************************************************************/
--------------------------------------------------------------------------------------------------------
 PROCEDURE get_Department_info(pid      IN cp_department_info.id%TYPE,
                               pname    IN cp_department_info.department_name %TYPE,
                               presult_set_cur OUT SYS_REFCURSOR) IS

    BEGIN

      IF pid IS NOT NULL THEN 
        OPEN presult_set_cur FOR
         SELECT t.id
              , t.department_name
              , t.short_name
              , t.email
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
           FROM cp_department_info t
          WHERE t.id = pid
            AND t.auth_status_id != c_auth_status_declined;
      ELSIF pname IS NOT NULL THEN
        OPEN presult_set_cur FOR
         SELECT t.id
                , t.department_name
                , t.short_name
                , t.email
                , t.auth_status_id
                , t.make_by
                , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
                , t.auth_1st_by
                , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
                , t.auth_2nd_by
                , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt                 
             FROM cp_department_info t
            WHERE t.department_name = pname
              AND t.auth_status_id != c_auth_status_declined;
      ELSE 
        OPEN presult_set_cur FOR
        SELECT t.id
              , t.department_name
              , t.short_name
              , t.email
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt                
           FROM cp_department_info t
          WHERE t.auth_status_id != c_auth_status_declined
       ORDER BY t.department_name ASC;
      END IF;

    EXCEPTION
      WHEN no_data_found THEN
        err.raise_error('DATA NOT FOUND');
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
    END get_Department_info;
--------------------------------------------------------------------------------------------------------
  PROCEDURE create_update_department_info(pid              IN cp_department_info.id%TYPE,
                                          pdepartment_name IN cp_department_info.department_name%TYPE,
                                          pshort_name      IN cp_department_info.short_name%TYPE,
                                          pemail           IN cp_department_info.email%TYPE,
                                          pauth_status_id  IN cp_department_info.auth_status_id%TYPE,
                                          pmake_by     IN cp_department_info.make_by%TYPE,
                                          pmake_dt     IN cp_department_info.make_dt%TYPE,
                                          pauth_1st_by IN cp_department_info.auth_1st_by%TYPE,
                                          pauth_1st_dt IN cp_department_info.auth_1st_dt%TYPE,
                                          pauth_2nd_by IN cp_department_info.auth_2nd_by%TYPE,
                                          pauth_2nd_dt IN cp_department_info.auth_2nd_dt%TYPE,
                                          presult      OUT ROWID,
                                          pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                                          perrmsg      OUT cp_menu_master.menu_title%TYPE)
    IS
      v_result_count NUMBER(2):= 0;
      v_department_id cp_department_info.id%TYPE ;
    BEGIN
      IF pid IS NOT NULL THEN
       SELECT COUNT(t.id)
          INTO v_result_count
          FROM cp_department_info t
         WHERE t.id = pid;
      ELSE
        SELECT COUNT(t.id)
          INTO v_result_count
          FROM cp_department_info t
         WHERE t.department_name = pdepartment_name;
        
        IF v_result_count > 0 THEN
           SELECT t.id
              INTO v_department_id
              FROM cp_department_info t
             WHERE t.department_name = pdepartment_name;
        END IF;
      END IF;
               
         IF v_result_count = 0 THEN
          
           SELECT 'DP' || LPAD(TO_NUMBER(NVL(SUBSTR(TO_CHAR(MAX(t.id)),
                 (LENGTH(TO_CHAR(MAX(t.id))) - 2),
                 LENGTH(TO_CHAR(MAX(t.id)))),0)) + 1,3,0)
            INTO v_department_id  
            FROM cp_department_info t; 
          
            INSERT 
              INTO cp_department_info 
              ( id
              , department_name
              , short_name
              , email
              , auth_status_id
              , make_by
              , make_dt
              , auth_1st_by
              , auth_1st_dt
              , auth_2nd_by
              , auth_2nd_dt
              )VALUES
              ( v_department_id
              , pdepartment_name
              , pshort_name
              , pemail
              , pauth_status_id
              , pmake_by
              , systimestamp
              , pauth_1st_by
              , pauth_1st_dt
              , pauth_2nd_by
              , pauth_2nd_dt
              )
              RETURNING ROWID INTO presult;
              pstatuscode := c_action_status_add;
         ELSE
            UPDATE cp_department_info t 
               SET department_name = pdepartment_name
                 , short_name = pshort_name
                 , email = pemail
                 , auth_status_id = pauth_status_id
                 , make_by = pmake_by
                 , make_dt = systimestamp
                 , auth_1st_by = pauth_1st_by
                 , auth_1st_dt = pauth_1st_dt
                 , auth_2nd_by = pauth_2nd_by
                 , auth_2nd_dt = pauth_2nd_dt
             WHERE t.id = v_department_id
             RETURNING ROWID INTO presult;   
               pstatuscode := c_action_status_edt;   
         END IF;       
     EXCEPTION
       WHEN NO_data_found THEN
            perrmsg := 'NO Data Found!';
  END create_update_department_info;
--------------------------------------------------------------------------------------------------------
  PROCEDURE delete_department_info(pid              IN cp_department_info.id%TYPE,
                                   pdepartment_name IN cp_department_info.department_name%TYPE,
                                   pmake_by         IN cp_department_info.make_by%TYPE,                                       
                                   presult      OUT cp_menu_master.menu_id%TYPE,
                                   pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                                   perrmsg      OUT cp_menu_master.menu_title%TYPE)
      IS
        v_result_count NUMBER(2):= 0;
        v_dept_info cp_department_info%ROWTYPE;
        v_department_id NVARCHAR2(20):= 0;
      BEGIN
         
          SELECT t.*
            INTO v_dept_info
            FROM cp_department_info t
           WHERE t.id = NVL(pid, t.id)
             AND t.department_name = NVL(pdepartment_name, t.department_name);
             
          UPDATE cp_department_info t 
             SET t.auth_status_id = c_auth_status_declined
                 , t.make_by = pmake_by
                 , t.make_dt = systimestamp
             WHERE t.id = NVL(pid, t.id)
               AND t.department_name = NVL(pdepartment_name, t.department_name);
          /*DELETE 
            FROM cp_department_info t
           WHERE t.id = NVL(pid, t.id)
             AND t.department_name = NVL(pdepartment_name, t.department_name);*/
          
          IF v_dept_info.id IS NULL THEN
             presult := null;
          ELSE
             presult := v_dept_info.id;
             pstatuscode := c_action_status_del;
          END IF;
         
       EXCEPTION
         WHEN NO_data_found THEN
              perrmsg := 'NO Data Found!';
  END delete_department_info;
  --------------------------------------------------------------------------------------------------------
  /*******************************************************************************************************
  *                                                                                                      *
  *                  Designation Information Table - Insert, Update, Delte                               *
  *                                                                                                      *
  *******************************************************************************************************/
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_designation_info(pid      IN cp_employee_designation.id%TYPE,
                                 pname    IN cp_employee_designation.designation_name%TYPE,
                                 presult_set_cur OUT SYS_REFCURSOR) IS

    BEGIN

      IF pid IS NOT NULL THEN 
        OPEN presult_set_cur FOR
         SELECT t.id
              , t.designation_name
              , t.short_name
              , t.grade
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
           FROM cp_employee_designation t
          WHERE t.id = pid
            AND t.auth_status_id != c_auth_status_declined;
      ELSIF pname IS NOT NULL THEN
        OPEN presult_set_cur FOR
         SELECT t.id
                , t.designation_name
                , t.short_name
                , t.grade
                , t.auth_status_id
                , t.make_by
                , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
                , t.auth_1st_by
                , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
                , t.auth_2nd_by
                , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt                 
             FROM cp_employee_designation t
            WHERE t.designation_name = pname
              AND t.auth_status_id != c_auth_status_declined;
      ELSE 
        OPEN presult_set_cur FOR
        SELECT t.id
              , t.designation_name
              , t.short_name
              , t.grade
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt                
           FROM cp_employee_designation t
          WHERE t.auth_status_id != c_auth_status_declined
       ORDER BY t.grade ASC;
      END IF;

    EXCEPTION
      WHEN no_data_found THEN
        err.raise_error('DATA NOT FOUND');
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
    END get_designation_info;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE create_update_designation_info(pid               IN cp_employee_designation.id%TYPE,
                                           pdesignation_name IN cp_employee_designation.designation_name%TYPE,
                                           pshort_name       IN cp_employee_designation.short_name%TYPE,
                                           pgrade            IN cp_employee_designation.grade%TYPE,
                                           pauth_status_id   IN cp_employee_designation.auth_status_id%TYPE,
                                           pmake_by     IN cp_employee_designation.make_by%TYPE,
                                           pmake_dt     IN cp_employee_designation.make_dt%TYPE,
                                           pauth_1st_by IN cp_employee_designation.auth_1st_by%TYPE,
                                           pauth_1st_dt IN cp_employee_designation.auth_1st_dt%TYPE,
                                           pauth_2nd_by IN cp_employee_designation.auth_2nd_by%TYPE,
                                           pauth_2nd_dt IN cp_employee_designation.auth_2nd_dt%TYPE,
                                           presult      OUT cp_menu_master.menu_id%TYPE,
                                           pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                                           perrmsg      OUT cp_menu_master.menu_title%TYPE)
    IS
      v_result_count NUMBER(2):= 0;
      v_designation_id NVARCHAR2(20):= 0;
    BEGIN
       IF pid IS NOT NULL THEN
        SELECT COUNT(t.id)
          INTO v_result_count
          FROM cp_employee_designation t
         WHERE t.id = pid;        
       ELSE
         SELECT COUNT(t.id)
          INTO v_result_count
          FROM cp_employee_designation t
         WHERE t.designation_name = pdesignation_name;
       END IF; 
         
         IF v_result_count = 0 THEN
            SELECT 'DG' || LPAD(TO_NUMBER(NVL(SUBSTR(TO_CHAR(MAX(t.id)),
                 (LENGTH(TO_CHAR(MAX(t.id))) - 2),
                 LENGTH(TO_CHAR(MAX(t.id)))),0)) + 1,3,0)
            INTO v_designation_id  
            FROM cp_employee_designation t;  
            
            INSERT 
              INTO cp_employee_designation 
              ( id
              , designation_name
              , short_name
              , grade
              , auth_status_id
              , make_by
              , make_dt
              , auth_1st_by
              , auth_1st_dt
              , auth_2nd_by
              , auth_2nd_dt
              )VALUES
              ( v_designation_id
              , pdesignation_name
              , pshort_name
              , pgrade
              , pauth_status_id
              , pmake_by
              , systimestamp
              , pauth_1st_by
              , pauth_1st_dt
              , pauth_2nd_by
              , pauth_2nd_dt
              );
              pstatuscode := c_action_status_add;                          
         ELSE
            UPDATE cp_employee_designation t 
               SET designation_name = pdesignation_name
                 , short_name = pshort_name
                 , grade = pgrade
                 , auth_status_id = pauth_status_id
                 , make_by = pmake_by
                 , make_dt = systimestamp
                 , auth_1st_by = pauth_1st_by
                 , auth_1st_dt = pauth_1st_dt
                 , auth_2nd_by = pauth_2nd_by
                 , auth_2nd_dt = pauth_2nd_dt
             WHERE t.id = pid;
               pstatuscode := c_action_status_edt;                    
         END IF; 
      
       presult := NVL(v_designation_id,pid);
       
     EXCEPTION
       WHEN NO_data_found THEN
            perrmsg := 'NO Data Found!';
  END create_update_designation_info;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE delete_designation_info(pid                IN cp_employee_designation.id%TYPE,
                                    pdesignation_name  IN cp_employee_designation.designation_name%TYPE, 
                                    pmake_by           IN cp_employee_designation.make_by%TYPE,                                       
                                    presult      OUT cp_menu_master.menu_id%TYPE,
                                    pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                                    perrmsg      OUT cp_menu_master.menu_title%TYPE)
      IS
        v_result_count NUMBER(2):= 0;
        v_deg_info cp_employee_designation%ROWTYPE;
      BEGIN
         
          SELECT t.*
            INTO v_deg_info
            FROM cp_employee_designation t
           WHERE t.id = NVL(pid, t.id)
             AND t.designation_name = NVL(pdesignation_name, t.designation_name);
             
          UPDATE cp_employee_designation t 
             SET t.auth_status_id = c_auth_status_declined
                 , t.make_by = pmake_by
                 , t.make_dt = systimestamp
           WHERE t.id = NVL(pid, t.id)
             AND t.designation_name = NVL(pdesignation_name, t.designation_name);
          /*DELETE 
            FROM cp_employee_designation t
           WHERE t.id = NVL(pid, t.id)
             AND t.designation_name = NVL(pdesignation_name, t.designation_name);*/
          
          IF v_deg_info.id IS NULL THEN
             presult := null;
          ELSE
             presult := v_deg_info.id;
             pstatuscode := c_action_status_del;
          END IF;
         
       EXCEPTION
         WHEN NO_data_found THEN
              perrmsg := 'NO Data Found!';
  END delete_designation_info;
  --------------------------------------------------------------------------------------------------------
  /*******************************************************************************************************
  *                                                                                                      *
  *                      Branch Information Table - Insert, Update, Delte                                *
  *                                                                                                      *
  *******************************************************************************************************/
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_branch_info(pbranch_id      IN cp_branch_info.branch_id%TYPE,
                          pbranch_name    IN cp_branch_info.branch_name%TYPE,
                          presult_set_cur OUT SYS_REFCURSOR) IS

    BEGIN

      IF pbranch_id IS NOT NULL THEN 
        OPEN presult_set_cur FOR
         SELECT t.branch_id
              , t.branch_name
              , t.branch_short_name
              , TO_CHAR(t.branch_open_dt,'DD/MM/YYYY') branch_open_dt
              , t.branch_closed_flag
              , TO_CHAR(t.branch_closed_dt,'DD/MM/YYYY') branch_closed_dt
              , t.address1
              , t.address2
              , t.thana_id
              , t.city_id
              , t.district_id
              , t.state_id
              , t.zip_code
              , t.mobile_no
              , t.phone_no
              , t.fax
              , t.email
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
           FROM cp_branch_info t
          WHERE t.branch_id = pbranch_id
            AND t.auth_status_id != c_auth_status_declined;
      ELSIF pbranch_name IS NOT NULL THEN
        OPEN presult_set_cur FOR
         SELECT t.branch_id
              , t.branch_name
              , t.branch_short_name
              , TO_CHAR(t.branch_open_dt,'DD/MM/YYYY') branch_open_dt
              , t.branch_closed_flag
              , TO_CHAR(t.branch_closed_dt,'DD/MM/YYYY') branch_closed_dt
              , t.address1
              , t.address2
              , t.thana_id
              , t.city_id
              , t.district_id
              , t.state_id
              , t.zip_code
              , t.mobile_no
              , t.phone_no
              , t.fax
              , t.email
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
           FROM cp_branch_info t
          WHERE t.branch_name = pbranch_name
            AND t.auth_status_id != c_auth_status_declined;
      ELSE 
        OPEN presult_set_cur FOR
        SELECT t.branch_id
              , t.branch_name
              , t.branch_short_name
              , TO_CHAR(t.branch_open_dt,'DD/MM/YYYY') branch_open_dt
              , t.branch_closed_flag
              , TO_CHAR(t.branch_closed_dt,'DD/MM/YYYY') branch_closed_dt
              , t.address1
              , t.address2
              , t.thana_id
              , t.city_id
              , t.district_id
              , t.state_id
              , t.zip_code
              , t.mobile_no
              , t.phone_no
              , t.fax
              , t.email
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
           FROM cp_branch_info t
          WHERE t.auth_status_id != c_auth_status_declined
       ORDER BY t.branch_id ASC;
      END IF;

    EXCEPTION
      WHEN no_data_found THEN
        err.raise_error('DATA NOT FOUND');
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
    END get_branch_info;
--------------------------------------------------------------------------------------------------------
  PROCEDURE create_update_branch_info(pbranch_id              IN cp_branch_info.branch_id%TYPE,
                                      pbranch_name            IN cp_branch_info.branch_name%TYPE,
                                      pbranch_short_name      IN cp_branch_info.branch_short_name%TYPE,
                                      pbranch_open_dt         IN cp_branch_info.branch_open_dt%TYPE,
                                      pbranch_closed_flag     IN cp_branch_info.branch_closed_flag%TYPE,
                                      pbranch_closed_dt IN cp_branch_info.branch_closed_dt%TYPE,
                                      paddress1         IN cp_branch_info.address1%TYPE,
                                      paddress2         IN cp_branch_info.address2%TYPE,
                                      pthana_id         IN cp_branch_info.thana_id%TYPE,
                                      pcity_id          IN cp_branch_info.city_id%TYPE,
                                      pdistrict_id      IN cp_branch_info.district_id%TYPE,
                                      pstate_id         IN cp_branch_info.state_id%TYPE,
                                      pcountry_id       IN cp_branch_info.country_id%TYPE,
                                      pzip_code         IN cp_branch_info.zip_code%TYPE,
                                      pmobile_no        IN cp_branch_info.mobile_no%TYPE,
                                      pphone_no         IN cp_branch_info.phone_no%TYPE,
                                      pfax              IN cp_branch_info.fax%TYPE,
                                      pemail            IN cp_branch_info.email%TYPE,
                                      pauth_status_id   IN cp_branch_info.auth_status_id%TYPE,
                                      pmake_by     IN cp_branch_info.make_by%TYPE,
                                      pmake_dt     IN cp_branch_info.make_dt%TYPE,
                                      pauth_1st_by IN cp_branch_info.auth_1st_by%TYPE,
                                      pauth_1st_dt IN cp_branch_info.auth_1st_dt%TYPE,
                                      pauth_2nd_by IN cp_branch_info.auth_2nd_by%TYPE,
                                      pauth_2nd_dt IN cp_branch_info.auth_2nd_dt%TYPE,
                                      presult      OUT cp_menu_master.menu_id%TYPE,
                                      pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                                      perrmsg      OUT cp_menu_master.menu_title%TYPE)
    IS
      v_result_count NUMBER(2):= 0;
      v_branch_id NVARCHAR2(20):= 0;
    BEGIN
      IF pbranch_id IS NOT NULL THEN
       SELECT COUNT(t.branch_id)
          INTO v_result_count
          FROM cp_branch_info t
         WHERE t.branch_id = pbranch_id;
      ELSE
        SELECT COUNT(t.branch_id)
          INTO v_result_count
          FROM cp_branch_info t
         WHERE t.branch_name = pbranch_name; 
      END IF;
         
         IF v_result_count = 0 THEN
           INSERT 
                  INTO cp_branch_info 
                  ( branch_id
                  , branch_name
                  , branch_short_name
                  , branch_open_dt
                  , branch_closed_flag
                  , branch_closed_dt
                  , address1
                  , address2
                  , thana_id
                  , city_id
                  , district_id
                  , state_id
                  , country_id
                  , zip_code
                  , mobile_no
                  , phone_no
                  , fax
                  , email              
                  , auth_status_id
                  , make_by
                  , make_dt
                  )VALUES
                  ( pbranch_id
                  , pbranch_name
                  , pbranch_short_name
                  , pbranch_open_dt
                  , pbranch_closed_flag
                  , pbranch_closed_dt
                  , paddress1
                  , paddress2
                  , pthana_id
                  , pcity_id
                  , pdistrict_id
                  , pstate_id
                  , pcountry_id
                  , pzip_code
                  , pmobile_no
                  , pphone_no
                  , pfax
                  , pemail              
                  , pauth_status_id
                  , pmake_by
                  , pmake_dt
                  );
                  pstatuscode := c_action_status_add;                 
         ELSE
            UPDATE cp_branch_info t 
               SET branch_id = pbranch_id
                 , branch_name = pbranch_name
                 , branch_short_name = pbranch_short_name
                 , branch_open_dt = pbranch_open_dt
                 , branch_closed_flag = pbranch_closed_flag
                 , branch_closed_dt = pbranch_closed_dt
                 , address1 = paddress1
                 , address2 = paddress2
                 , thana_id = pthana_id
                 , city_id = pcity_id
                 , district_id = pdistrict_id
                 , state_id = pstate_id
                 , country_id = pcountry_id
                 , zip_code = pzip_code
                 , mobile_no = pmobile_no
                 , phone_no = pphone_no
                 , fax = pfax
                 , email = pemail
                 , make_by = pmake_by
                 , make_dt= pmake_dt    
                 , auth_status_id = pauth_status_id
                 , auth_1st_by = pauth_1st_by
                 , auth_1st_dt = pauth_1st_dt
                 , auth_2nd_by = pauth_2nd_by
                 , auth_2nd_dt = pauth_2nd_dt
             WHERE t.branch_id = pbranch_id;
             pstatuscode := c_action_status_edt;           
         END IF; 
            presult := pbranch_id;
       
     EXCEPTION
       WHEN NO_data_found THEN
            perrmsg := 'NO Data Found!';
  END create_update_branch_info;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE delete_branch_info(pbranch_id    IN cp_branch_info.branch_id%TYPE,
                               pbranch_name  IN cp_branch_info.branch_name%TYPE,
                               pmake_by      IN cp_branch_info.make_by%TYPE,                                       
                               presult      OUT cp_menu_master.menu_id%TYPE,
                               pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                               perrmsg      OUT cp_menu_master.menu_title%TYPE)
      IS
        v_result_count NUMBER(2):= 0;
        v_branch_info cp_branch_info%ROWTYPE;
      BEGIN
         
          SELECT t.*
            INTO v_branch_info
            FROM cp_branch_info t
           WHERE t.branch_id = NVL(pbranch_id, t.branch_id)
             AND t.branch_name = NVL(pbranch_name, t.branch_name);
        
          UPDATE cp_branch_info t 
             SET t.auth_status_id = c_auth_status_declined
               , t.make_by = pmake_by
               , t.make_dt = systimestamp
           WHERE t.branch_id = NVL(pbranch_id, t.branch_id)
             AND t.branch_name = NVL(pbranch_name, t.branch_name);
          /*DELETE 
            FROM cp_branch_info t
           WHERE t.branch_id = NVL(pbranch_id, t.branch_id)
             AND t.branch_name = NVL(pbranch_name, t.branch_name);*/
          
          IF v_branch_info.branch_id IS NULL THEN
             presult := null;
          ELSE
            presult := v_branch_info.branch_id;
            pstatuscode := c_action_status_del;
          END IF;
         
       EXCEPTION
         WHEN NO_data_found THEN
              perrmsg := 'NO Data Found!';
  END delete_branch_info;
  --------------------------------------------------------------------------------------------------------
  /*******************************************************************************************************
  *                                                                                                      *
  *                      Module Information Table - Insert, Update, Delte                                *
  *                                                                                                      *
  *******************************************************************************************************/
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_module_info(pmodule_id      IN cp_module_info.module_id%TYPE,
                            pmodule_name    IN cp_module_info.module_name%TYPE,
                            presult_set_cur OUT SYS_REFCURSOR) IS

    BEGIN

      IF pmodule_id IS NOT NULL THEN 
        OPEN presult_set_cur FOR
         SELECT t.module_id
              , t.module_name
              , t.module_short_name
              , t.module_ui_ip
              , t.module_api_ip
              , t.module_nevigation_link
              , t.module_user_id
              , t.module_password
              , t.module_order
              , t.module_image
              , t.module_color_class
              , t.module_font_awesome
              , t.module_i_class
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
           FROM cp_module_info t
          WHERE t.module_id = pmodule_id
            AND t.auth_status_id != c_auth_status_declined;
      ELSIF pmodule_name IS NOT NULL THEN
        OPEN presult_set_cur FOR
         SELECT t.module_id
              , t.module_name
              , t.module_short_name
              , t.module_ui_ip
              , t.module_api_ip
              , t.module_nevigation_link
              , t.module_user_id
              , t.module_password
              , t.module_order
              , t.module_image
              , t.module_color_class
              , t.module_font_awesome
              , t.module_i_class
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
           FROM cp_module_info t
          WHERE t.module_name = pmodule_name
            AND t.auth_status_id != c_auth_status_declined;
      ELSE 
        OPEN presult_set_cur FOR
        SELECT t.module_id
              , t.module_name
              , t.module_short_name
              , t.module_ui_ip
              , t.module_api_ip
              , t.module_nevigation_link
              , t.module_user_id
              , t.module_password
              , t.module_order
              , t.module_image
              , t.module_color_class
              , t.module_font_awesome
              , t.module_i_class
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
           FROM cp_module_info t
          WHERE t.auth_status_id != c_auth_status_declined 
       ORDER BY t.module_id ASC;
      END IF;

    EXCEPTION
      WHEN no_data_found THEN
        err.raise_error('DATA NOT FOUND');
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
    END get_module_info;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE create_update_module_info(pmodule_id            IN cp_module_info.module_id%TYPE,
                                      pmodule_name          IN cp_module_info.module_name%TYPE,
                                      pmodule_short_name    IN cp_module_info.module_short_name%TYPE,
                                      pmodule_ui_ip         IN cp_module_info.module_ui_ip%TYPE,
                                      pmodule_api_ip        IN cp_module_info.module_api_ip%TYPE,
                                      pmodule_nevigation_link     IN cp_module_info.module_nevigation_link%TYPE,
                                      pmodule_user_id       IN cp_module_info.module_user_id%TYPE,
                                      pmodule_password      IN cp_module_info.module_password%TYPE,
                                      pmodule_order         IN cp_module_info.module_order%TYPE,
                                      pmodule_image         IN cp_module_info.module_image%TYPE,
                                      pmodule_color_class   IN cp_module_info.module_color_class%TYPE,
                                      pmodule_font_awesome  IN cp_module_info.module_font_awesome%TYPE,
                                      pmodule_i_class       IN cp_module_info.module_i_class%TYPE,                                      
                                      pauth_status_id   IN cp_module_info.auth_status_id%TYPE,
                                      pmake_by     IN cp_module_info.make_by%TYPE,
                                      pmake_dt     IN cp_module_info.make_dt%TYPE,
                                      pauth_1st_by IN cp_module_info.auth_1st_by%TYPE,
                                      pauth_1st_dt IN cp_module_info.auth_1st_dt%TYPE,
                                      pauth_2nd_by IN cp_module_info.auth_2nd_by%TYPE,
                                      pauth_2nd_dt IN cp_module_info.auth_2nd_dt%TYPE,
                                      presult      OUT cp_module_info.module_id%TYPE,
                                      pstatuscode  OUT cp_module_info.module_id%TYPE,
                                      perrmsg      OUT cp_module_info.module_name%TYPE
                                      )
    IS
      v_result_count NUMBER(2):= 0;
      v_module_id NVARCHAR2(20):= null;
    BEGIN
      If pmodule_id IS NOT NULL THEN
        SELECT COUNT(t.module_id)
          INTO v_result_count
          FROM cp_module_info t
         WHERE t.module_id = pmodule_id;
      ELSE
        SELECT COUNT(t.module_id)
          INTO v_result_count
          FROM cp_module_info t
         WHERE t.module_name = pmodule_name;
      END IF;
         
         IF v_result_count = 0 THEN
           
           SELECT 'MOD' || LPAD(TO_NUMBER(NVL(SUBSTR(TO_CHAR(MAX(t.module_id)),
                        (LENGTH(TO_CHAR(MAX(t.module_id))) - 2),
                              LENGTH(TO_CHAR(MAX(t.module_id)))),0)) + 1,5,0)
             INTO v_module_id  
             FROM cp_module_info t; 
           Dbms_Output.put_line(v_module_id);
           INSERT 
             INTO cp_module_info t
                ( t.module_id
                , t.module_name
                , t.module_short_name
                , t.module_ui_ip
                , t.module_api_ip
                , t.module_nevigation_link
                , t.module_user_id
                , t.module_password
                , t.module_order
                , t.module_image
                , t.module_color_class
                , t.module_font_awesome
                , t.module_i_class           
                , t.auth_status_id
                , t.make_by
                , t.make_dt
                , t.auth_1st_by
                , t.auth_1st_dt
                , t.auth_2nd_by
                , t.auth_2nd_dt
                )VALUES
                ( v_module_id
                , pmodule_name
                , pmodule_short_name
                , pmodule_ui_ip
                , pmodule_api_ip
                , pmodule_nevigation_link
                , pmodule_user_id
                , pmodule_password
                , pmodule_order
                , pmodule_image
                , pmodule_color_class
                , pmodule_font_awesome
                , pmodule_i_class               
                , pauth_status_id
                , pmake_by
                , pmake_dt
                , pauth_1st_by
                , pauth_1st_dt
                , pauth_2nd_by
                , pauth_2nd_dt
                );  
                pstatuscode := c_action_status_add;      
         ELSE
            UPDATE cp_module_info t 
               SET t.module_name = pmodule_name
                 , t.module_short_name = pmodule_short_name
                 , t.module_ui_ip = pmodule_ui_ip
                 , t.module_api_ip = pmodule_api_ip
                 , t.module_nevigation_link = pmodule_nevigation_link
                 , t.module_user_id = pmodule_user_id
                 , t.module_password = pmodule_password
                 , t.module_order = pmodule_order
                 , t.module_image = pmodule_image
                 , t.module_color_class = pmodule_color_class
                 , t.module_font_awesome = pmodule_font_awesome
                 , t.module_i_class = pmodule_i_class            
                 , t.auth_status_id = pauth_status_id
                 , t.auth_1st_by = pauth_1st_by
                 , t.auth_1st_dt = pauth_1st_dt
                 , t.auth_2nd_by = pauth_2nd_by
                 , t.auth_2nd_dt = pauth_2nd_dt
             WHERE t.module_id = pmodule_id;  
             pstatuscode := c_action_status_edt;           
         END IF; 
       presult := NVL(v_module_id,pmodule_id);
       
     EXCEPTION
       WHEN NO_data_found THEN
            perrmsg := 'NO Data Found!';
  END create_update_module_info;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE delete_module_info(pmodule_id    IN cp_branch_info.branch_id%TYPE,
                               pmodule_name  IN cp_branch_info.branch_name%TYPE, 
                               pmake_by      IN cp_branch_info.make_by%TYPE,                                      
                               presult      OUT cp_module_info.module_id%TYPE,
                               pstatuscode  OUT cp_module_info.module_id%TYPE,
                               perrmsg      OUT cp_module_info.module_name%TYPE)
      IS
        v_result_count NUMBER(2):= 0;
        v_module_info cp_module_info%ROWTYPE;
      BEGIN
         
          SELECT t.*
            INTO v_module_info
            FROM cp_module_info t
           WHERE t.module_id = NVL(pmodule_id, t.module_id)
             AND t.module_name = NVL(pmodule_name, t.module_name);
             
           UPDATE cp_module_info t 
             SET t.auth_status_id = c_auth_status_unauthorized
               , t.make_by = pmake_by
               , t.make_dt = systimestamp
           WHERE t.module_id = NVL(pmodule_id, t.module_id)
             AND t.module_name = NVL(pmodule_name, t.module_name)
             RETURNING ROWID INTO presult;
          /*DELETE 
            FROM cp_module_info t
           WHERE t.module_id = NVL(pmodule_id, t.module_id)
             AND t.module_name = NVL(pmodule_name, t.module_name);*/
          
          IF v_module_info.module_id IS NULL THEN
             presult := null;
          ELSE
             pstatuscode := c_action_status_del;
          END IF;
         
       EXCEPTION
         WHEN NO_data_found THEN
              perrmsg := 'No data found!';
  END delete_module_info;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE create_update_upload_document_config(pmodule_id  IN cp_document_upload_config.module_id%TYPE,
                                                  pftp_location   IN   cp_document_upload_config.ftp_location%TYPE,
                                                  pftp_folder_nm  IN   cp_document_upload_config.ftp_folder_nm%TYPE,
                                                  psave_filepath  IN cp_document_upload_config.save_filepath%TYPE,
                                                  pftp_user_nm  IN cp_document_upload_config.ftp_user_nm%TYPE,
                                                  pftp_password IN cp_document_upload_config.ftp_password%TYPE,
                                                  pencrypt_flag IN cp_document_upload_config.encrypt_flag%TYPE,
                                                  plocal_decrypt_filepath  IN cp_document_upload_config.local_decrypt_filepath%TYPE,
                                                  plocal_filepath   IN cp_document_upload_config.local_filepath%TYPE,
                                                  pftp_flag         IN cp_document_upload_config.ftp_flag%TYPE,      
                                                  pauth_status_id   IN cp_document_upload_config.auth_status_id%TYPE,
                                                  pmake_by     IN cp_document_upload_config.make_by%TYPE,
                                                  pmake_dt     IN cp_document_upload_config.make_dt%TYPE,
                                                  pauth_1st_by IN cp_document_upload_config.auth_1st_by%TYPE,
                                                  pauth_1st_dt IN cp_document_upload_config.auth_1st_dt%TYPE,
                                                  pauth_2nd_by IN cp_document_upload_config.auth_2nd_by%TYPE,
                                                  pauth_2nd_dt IN cp_document_upload_config.auth_2nd_dt%TYPE,
                                                  presult      OUT cp_document_upload_config.module_id%TYPE,
                                                  pstatuscode  OUT cp_document_upload_config.module_id%TYPE,
                                                  perrmsg      OUT cp_document_upload_config.module_id%TYPE
                                                  )
    IS
      v_result_count NUMBER(2):= 0;
      v_module_id NVARCHAR2(20):= null;
    BEGIN
      If pmodule_id IS NOT NULL THEN
        SELECT COUNT(t.module_id)
          INTO v_result_count
          FROM cp_document_upload_config t
         WHERE t.module_id = pmodule_id;
      END IF;   
       
         IF v_result_count = 0 THEN          
           INSERT 
             INTO cp_document_upload_config t
                ( t.module_id
                , t.ftp_location
                , t.ftp_folder_nm
                , t.save_filepath
                , t.ftp_user_nm
                , t.ftp_password
                , t.encrypt_flag
                , t.local_decrypt_filepath
                , t.local_filepath
                , t.ftp_flag          
                , t.auth_status_id
                , t.make_by
                , t.make_dt
                , t.auth_1st_by
                , t.auth_1st_dt
                , t.auth_2nd_by
                , t.auth_2nd_dt
                )VALUES
                ( pmodule_id
                , pftp_location
                , pftp_folder_nm
                , psave_filepath
                , pftp_user_nm
                , pftp_password
                , pencrypt_flag
                , plocal_decrypt_filepath
                , plocal_filepath
                , pftp_flag               
                , pauth_status_id
                , pmake_by
                , systimestamp
                , pauth_1st_by
                , pauth_1st_dt
                , pauth_2nd_by
                , pauth_2nd_dt
                );  
                pstatuscode := c_action_status_add;      
         ELSE
            UPDATE cp_document_upload_config t 
               SET t.module_id = pmodule_id
                 , t.ftp_location = pftp_location
                 , t.ftp_folder_nm = pftp_folder_nm
                 , t.save_filepath = psave_filepath
                 , t.ftp_user_nm = pftp_user_nm
                 , t.ftp_password = pftp_password
                 , t.encrypt_flag = pencrypt_flag
                 , t.local_decrypt_filepath = plocal_decrypt_filepath
                 , t.local_filepath = plocal_filepath
                 , t.ftp_flag = pftp_flag          
                 , t.auth_status_id = pauth_status_id
                 , t.auth_1st_by = pauth_1st_by
                 , t.auth_1st_dt = systimestamp
                 , t.auth_2nd_by = pauth_2nd_by
                 , t.auth_2nd_dt = systimestamp
             WHERE t.module_id = pmodule_id;  
             pstatuscode := c_action_status_edt;           
         END IF; 
       presult := NVL(v_module_id,pmodule_id);
       
     EXCEPTION
       WHEN NO_data_found THEN
            perrmsg := 'NO Data Found!';
  END create_update_upload_document_config;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_document_upload_configuration(pmodule_id      IN cp_document_upload_config.module_id%TYPE,
                                              presult_set_cur OUT SYS_REFCURSOR) IS

    BEGIN 
        OPEN presult_set_cur FOR
         SELECT t.module_id
              , t.ftp_location
              , t.ftp_folder_nm
              , t.save_filepath
              , t.ftp_user_nm
              , t.ftp_password
              , t.encrypt_flag
              , t.local_decrypt_filepath 
              , t.local_filepath
              , t.ftp_flag
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
           FROM cp_document_upload_config t
          WHERE t.module_id = NVL(pmodule_id,t.module_id)
            AND t.auth_status_id = c_auth_status_authorized;

    EXCEPTION
      WHEN no_data_found THEN
        err.raise_error('DATA NOT FOUND');
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
  END get_document_upload_configuration;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE create_application_roles(prole_id          IN cp_application_roles.role_id%TYPE,
                                     pmodule_id        IN cp_application_roles.module_id%TYPE,
                                     prole_name        IN cp_application_roles.role_name%TYPE,
                                     papi_access_role  IN cp_application_roles.api_access_role%TYPE,                                    
                                     pauth_status_id   IN cp_application_roles.auth_status_id%TYPE,
                                     pmake_by     IN cp_application_roles.make_by%TYPE,
                                     pmake_dt     IN cp_application_roles.make_dt%TYPE,
                                     pauth_1st_by IN cp_application_roles.auth_1st_by%TYPE,
                                     pauth_1st_dt IN cp_application_roles.auth_1st_dt%TYPE,
                                     pauth_2nd_by IN cp_application_roles.auth_2nd_by%TYPE,
                                     pauth_2nd_dt IN cp_application_roles.auth_2nd_dt%TYPE,
                                     presult      OUT cp_application_roles.role_name%TYPE,
                                     pstatuscode  OUT cp_application_roles.role_name%TYPE,
                                     perrmsg      OUT cp_application_roles.role_name%TYPE
                                    )
    IS
      v_result_count NUMBER(2):= 0;
      v_role_id NVARCHAR2(20):= null;
    BEGIN
      If pmodule_id IS NOT NULL THEN
        SELECT COUNT(t.module_id)
          INTO v_result_count
          FROM cp_application_roles t
         WHERE t.role_name = prole_name
           AND t.module_id = pmodule_id;
      END IF;
         
         IF v_result_count = 0 THEN
           
           SELECT 'MRL' || LPAD(TO_NUMBER(NVL(SUBSTR(TO_CHAR(MAX(t.role_id)),
                        (LENGTH(TO_CHAR(MAX(t.role_id))) - 2),
                              LENGTH(TO_CHAR(MAX(t.role_id)))),0)) + 1,5,0)
             INTO v_role_id  
             FROM cp_application_roles t; 
           Dbms_Output.put_line(v_role_id);
           INSERT 
             INTO cp_application_roles t
                ( t.role_id
                , t.module_id
                , t.role_name
                , t.api_access_role          
                , t.auth_status_id
                , t.make_by
                , t.make_dt
                )VALUES
                ( v_role_id
                , pmodule_id
                , prole_name
                , papi_access_role              
                , pauth_status_id
                , pmake_by
                , systimestamp
                );  
                pstatuscode := c_action_status_add;      
         ELSE
            UPDATE cp_application_roles t 
               SET t.module_id = pmodule_id
                 , t.role_name = prole_name
                 , t.api_access_role = papi_access_role         
                 , t.auth_status_id = pauth_status_id
             WHERE t.role_id = prole_id;  
             pstatuscode := c_action_status_edt;           
         END IF; 
       presult := NVL(prole_id,v_role_id);
       
     EXCEPTION
       WHEN NO_data_found THEN
            perrmsg := 'NO Data Found!';
  END create_application_roles;
  
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_application_roles_list(pmodule_id      IN cp_application_roles.module_id%TYPE,
                                       puser_id        IN cp_application_roles.module_id%TYPE,
                                       presult_set_cur OUT SYS_REFCURSOR) IS
    v_user_id "AspNetUsers"."Id"%TYPE;
    perrmsg cp_application_roles.module_id%TYPE;
    BEGIN

      IF pmodule_id IS NOT NULL AND puser_id IS NULL THEN
        OPEN presult_set_cur FOR
         SELECT t.role_id
              , t.module_id
              , m.module_name
              , t.role_name
              , t.api_access_role
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
           FROM CP_APPLICATION_ROLES t,
                cp_module_info m
          WHERE t.module_id = pmodule_id
            AND t.module_id = m.module_id
            AND t.auth_status_id = c_auth_status_authorized
            AND m.auth_status_id = c_auth_status_authorized;
      ELSIF puser_id IS NOT NULL AND pmodule_id IS NULL THEN
        find_userid_by_name_id(puser_id, v_user_id, perrmsg);
        OPEN presult_set_cur FOR
         SELECT t.role_id
              , t.module_id
              , m2.module_name
              , t.role_name
              , t.api_access_role
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
           FROM cp_user_module m,
                cp_module_info m2,
                cp_application_roles t             
          WHERE m.user_id = v_user_id 
            AND m.module_id = m2.module_id
            AND m.role_id = t.role_id
            AND t.auth_status_id = c_auth_status_authorized
            AND m.auth_status_id = c_auth_status_authorized
            AND m2.auth_status_id = c_auth_status_authorized;
      ELSE
        OPEN presult_set_cur FOR
         SELECT t.role_id
              , t.module_id
              , m.module_name
              , t.role_name
              , t.api_access_role
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
           FROM cp_application_roles t,
                cp_module_info m
          WHERE t.auth_status_id = c_auth_status_authorized
            AND m.auth_status_id = c_auth_status_authorized
            AND t.module_id = m.module_id;
      END IF;
    EXCEPTION
      WHEN no_data_found THEN
        err.raise_error('DATA NOT FOUND');
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
  END get_application_roles_list;
  --------------------------------------------------------------------------------------------------------
  /*******************************************************************************************************
  *                                                                                                      *
  *                                       All Kind of user permission                                    *
  *                                                                                                      *
  *******************************************************************************************************/
  --------------------------------------------------------------------------------------------------------
  PROCEDURE find_userid_by_name_id(puser_id   IN "AspNetUsers"."Id"%TYPE,
                                   presult    OUT "AspNetUsers"."Id"%TYPE,
                                   perrmsg    OUT nvarchar2
                                  ) IS
    
    v_user_id "AspNetUsers"."Id"%TYPE;
    v_result_count NUMBER(2) := 0;
    BEGIN      
       SELECT COUNT(t."Id")
         INTO v_result_count
         FROM "AspNetUsers" t
       WHERE t."UserName" = puser_id;
       
       IF v_result_count > 0 THEN
         SELECT t."Id"
           INTO v_user_id
           FROM "AspNetUsers" t
          WHERE t."UserName" = puser_id;
       ELSE
         SELECT t."Id"
           INTO v_user_id
           FROM "AspNetUsers" t
          WHERE t."Id" = puser_id;
       END IF;
    
       presult := v_user_id;
    EXCEPTION
      WHEN no_data_found THEN
        perrmsg:= 'User Not Found!';
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
  END find_userid_by_name_id;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE assign_department_to_user(pid               IN cp_user_department.id%TYPE,
                                      puser_id          IN "AspNetUsers"."Id"%TYPE,
                                      pdepartment_id    IN cp_employee_designation.id%TYPE,
                                      pauth_status_id   IN cp_user_department.auth_status_id%TYPE,
                                      pmake_by     IN cp_user_department.make_by%TYPE,
                                      pmake_dt     IN cp_user_department.make_dt%TYPE,
                                      pauth_1st_by IN cp_user_department.auth_1st_by%TYPE,
                                      pauth_1st_dt IN cp_user_department.auth_1st_dt%TYPE,
                                      pauth_2nd_by IN cp_user_department.auth_2nd_by%TYPE,
                                      pauth_2nd_dt IN cp_user_department.auth_2nd_dt%TYPE,
                                      presult      OUT cp_user_department.id%TYPE,
                                      pstatuscode  OUT cp_user_department.id%TYPE,
                                      perrmsg      OUT cp_department_info.department_name%TYPE
                                     ) IS
    
    v_user_id "AspNetUsers"."Id"%TYPE;
    v_result_count NUMBER(2) := 0;
    v_duplicate_count NUMBER(2) := 0;
    v_tbale_id cp_employee_designation.id%TYPE;
    BEGIN       
               
       find_userid_by_name_id(puser_id, v_user_id, perrmsg);
       
       SELECT COUNT(t.id)
         INTO v_result_count
         FROM cp_user_department t
        WHERE t.user_id = v_user_id
          AND t.id = pid;     
       
       SELECT COUNT(t.id)
         INTO v_duplicate_count
         FROM cp_user_department t
        WHERE t.user_id = v_user_id
          AND t.id = pid
          AND t.department_id = pdepartment_id;          
          
       IF perrmsg IS NOT NULL THEN
          err.raise_error(perrmsg);
       END IF;
       
       IF v_duplicate_count != 0 THEN 
             pstatuscode := c_action_status_edt;
         <<exit_abort>>
         return;
       END IF;  
       
       IF v_result_count = 0 THEN
         SELECT LPAD(TO_NUMBER(NVL(MAX(ID),0)) + 1,5,0)
           INTO v_tbale_id  
           FROM cp_user_department t;  
         
           INSERT 
             INTO cp_user_department 
                ( id
                , department_id
                , user_id
                , auth_status_id
                , make_by
                , make_dt
                , auth_1st_by
                , auth_1st_dt
                , auth_2nd_by
                , auth_2nd_dt
                )
          VALUES
                ( v_tbale_id
                , pdepartment_id
                , v_user_id
                , pauth_status_id
                , pmake_by
                , systimestamp
                , pauth_1st_by
                , pauth_1st_dt
                , pauth_2nd_by
                , pauth_2nd_dt
                )
                RETURNING ROWID INTO presult;
                pstatuscode := c_action_status_add;
       /*ELSE
         IF pid IS NOT NULL THEN
           SELECT t.id
             INTO v_tbale_id
             FROM cp_user_department t
            WHERE t.id = pid; 
         ELSE
           SELECT t.id
             INTO v_tbale_id
             FROM cp_user_department t
            WHERE t.user_id = v_user_id
              AND t.department_id = pdepartment_id;
         END IF;
          
           UPDATE cp_user_department t 
               SET  t.user_id = v_user_id
                 , t.department_id = pdepartment_id
                 , auth_status_id = pauth_status_id
                 , auth_1st_by = pauth_1st_by
                 , auth_1st_dt = pauth_1st_dt
                 , auth_2nd_by = pauth_2nd_by
                 , auth_2nd_dt = pauth_2nd_dt
             WHERE t.id = v_tbale_id
             RETURNING ROWID INTO presult;
             pstatuscode := c_action_status_edt;*/
       END IF;
    EXCEPTION
      WHEN no_data_found THEN
        perrmsg:= 'Unable to save!';
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
  END assign_department_to_user;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE assign_designation_to_user(pid               IN cp_user_designation.id%TYPE,
                                       puser_id          IN "AspNetUsers"."Id"%TYPE,
                                       pdesignation_id   IN cp_user_designation.id%TYPE,
                                       pauth_status_id   IN cp_user_designation.auth_status_id%TYPE,
                                       pmake_by     IN cp_user_designation.make_by%TYPE,
                                       pmake_dt     IN cp_user_designation.make_dt%TYPE,
                                       pauth_1st_by IN cp_user_designation.auth_1st_by%TYPE,
                                       pauth_1st_dt IN cp_user_designation.auth_1st_dt%TYPE,
                                       pauth_2nd_by IN cp_user_designation.auth_2nd_by%TYPE,
                                       pauth_2nd_dt IN cp_user_designation.auth_2nd_dt%TYPE,
                                       presult      OUT cp_user_designation.id%TYPE,
                                       pstatuscode  OUT cp_user_designation.id%TYPE,
                                       perrmsg      OUT cp_employee_designation.designation_name%TYPE
                                      ) IS
    
    v_user_id "AspNetUsers"."Id"%TYPE;
    v_result_count NUMBER(2) := 0;
    v_duplicate_count NUMBER(2) := 0;
    v_tbale_id cp_user_designation.id%TYPE;
    BEGIN       
               
       find_userid_by_name_id(puser_id, v_user_id, perrmsg);
       
       SELECT COUNT(t.id)
         INTO v_result_count
         FROM cp_user_designation t
        WHERE t.user_id = v_user_id
          AND t.id = pid;
       
       SELECT COUNT(t.id)
         INTO v_duplicate_count
         FROM cp_user_designation t
        WHERE t.user_id = v_user_id
          AND t.id = pid
          AND t.designation_id = pdesignation_id;
       
       IF perrmsg IS NOT NULL THEN
          err.raise_error(perrmsg);
       END IF;
       
       IF v_duplicate_count != 0 THEN 
             pstatuscode := c_action_status_edt;
         <<exit_abort>>
         return;
       END IF;     
       IF v_result_count = 0 THEN
         SELECT LPAD(TO_NUMBER(NVL(MAX(ID),0)) + 1,5,0)
           INTO v_tbale_id  
           FROM cp_user_designation t;  
           
           INSERT 
             INTO cp_user_designation 
                ( id
                , designation_id
                , user_id
                , auth_status_id
                , make_by
                , make_dt
                , auth_1st_by
                , auth_1st_dt
                , auth_2nd_by
                , auth_2nd_dt
                )
          VALUES
                ( v_tbale_id
                , pdesignation_id
                , v_user_id
                , pauth_status_id
                , pmake_by
                , systimestamp
                , pauth_1st_by
                , pauth_1st_dt
                , pauth_2nd_by
                , pauth_2nd_dt
                )RETURNING ROWID INTO presult;
                pstatuscode := c_action_status_add;
       /*ELSE
         IF pid IS NOT NULL THEN
           SELECT t.id
             INTO v_tbale_id
             FROM cp_user_designation t
            WHERE t.id = pid;
         ELSE
           SELECT t.id
             INTO v_tbale_id
             FROM cp_user_designation t
            WHERE t.user_id = v_user_id
              AND t.designation_id = pdesignation_id; 
         END IF; 
            
           UPDATE cp_user_designation t 
               SET t.user_id = v_user_id
                 , t.designation_id = pdesignation_id
                 , auth_status_id = pauth_status_id
                 , auth_1st_by = pauth_1st_by
                 , auth_1st_dt = pauth_1st_dt
                 , auth_2nd_by = pauth_2nd_by
                 , auth_2nd_dt = pauth_2nd_dt
             WHERE t.id = v_tbale_id;
             pstatuscode := c_action_status_edt;*/
       END IF;
       --presult := v_tbale_id;
    EXCEPTION
      WHEN no_data_found THEN
        perrmsg:= 'Unable to save!';
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
  END assign_designation_to_user;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE assign_module_to_user(pid               IN cp_user_module.permission_id%TYPE,
                                  puser_id          IN "AspNetUsers"."Id"%TYPE,
                                  pmodule_id        IN cp_module_info.module_id%TYPE,
                                  prole_id          IN cp_user_module.role_id%TYPE,
                                  pauth_status_id   IN cp_user_module.auth_status_id%TYPE,
                                  plast_action      IN NVARCHAR2,
                                  pmake_by     IN cp_user_module.make_by%TYPE,
                                  pmake_dt     IN cp_user_module.make_dt%TYPE,
                                  pauth_1st_by IN cp_user_module.auth_1st_by%TYPE,
                                  pauth_1st_dt IN cp_user_module.auth_1st_dt%TYPE,
                                  pauth_2nd_by IN cp_user_module.auth_2nd_by%TYPE,
                                  pauth_2nd_dt IN cp_user_module.auth_2nd_dt%TYPE,
                                  presult      OUT cp_user_module.permission_id%TYPE,
                                  pstatuscode  OUT cp_user_module.permission_id%TYPE,
                                  perrmsg      OUT cp_module_info.module_name%TYPE
                                 ) IS
    
    v_user_id "AspNetUsers"."Id"%TYPE;
    v_result_count NUMBER(2) := 0;
    v_tbale_id cp_module_info.module_id%TYPE;
    BEGIN       
       IF puser_id IS NOT NULL THEN         
        find_userid_by_name_id(puser_id, v_user_id, perrmsg);
       END IF; 
       
       SELECT COUNT(t.permission_id)
         INTO v_result_count
         FROM cp_user_module t
        WHERE t.user_id = v_user_id
          AND t.permission_id = pid;     
       
       IF perrmsg IS NOT NULL THEN
          err.raise_error(perrmsg);
       END IF;
       
       IF plast_action = 'ADD' THEN
         SELECT LPAD(TO_NUMBER(NVL(MAX(permission_id),0)) + 1,5,0)
           INTO v_tbale_id  
           FROM cp_user_module t;  
         
           INSERT 
             INTO cp_user_module 
                ( permission_id
                , module_id
                , user_id
                , role_id
                , auth_status_id
                , make_by
                , make_dt
                , auth_1st_by
                , auth_1st_dt
                , auth_2nd_by
                , auth_2nd_dt
                )
          VALUES
                ( v_tbale_id
                , pmodule_id
                , v_user_id
                , prole_id
                , pauth_status_id
                , pmake_by
                , systimestamp
                , pauth_1st_by
                , pauth_1st_dt
                , pauth_2nd_by
                , pauth_2nd_dt
                )RETURNING ROWID INTO presult;
                pstatuscode := c_action_status_add;
       ELSIF plast_action = 'DEL' THEN
         IF pid IS NOT NULL THEN
           SELECT t.permission_id
             INTO v_tbale_id
             FROM cp_user_module t
            WHERE t.permission_id = pid; 
         ELSE 
           SELECT t.permission_id
             INTO v_tbale_id
             FROM cp_user_module t
            WHERE t.user_id = v_user_id
              AND t.module_id = pmodule_id; 
         END IF;
          
            UPDATE cp_user_module t 
               SET t.auth_status_id = c_auth_status_unauthorized
                 , t.make_by = pmake_by
                 , t.make_dt = systimestamp
             WHERE t.permission_id = v_tbale_id
             RETURNING ROWID INTO presult;
             pstatuscode := c_action_status_del;
       ELSIF plast_action = 'EDT' THEN
         IF pid IS NOT NULL THEN
           SELECT t.permission_id
             INTO v_tbale_id
             FROM cp_user_module t
            WHERE t.permission_id = pid; 
         ELSE
           SELECT t.permission_id
             INTO v_tbale_id
             FROM cp_user_module t
            WHERE t.user_id = v_user_id
              AND t.module_id = pmodule_id; 
         END IF;
          
           UPDATE cp_user_module t 
               SET  t.user_id = v_user_id
                 , t.role_id   = prole_id
                 , auth_status_id = c_auth_status_unauthorized
                 , t.make_by = pmake_by
                 , t.make_dt = systimestamp
             WHERE t.permission_id = v_tbale_id
             RETURNING ROWID INTO presult;
             pstatuscode := c_action_status_edt;
       END IF;
       --presult := v_tbale_id;
    EXCEPTION
      WHEN no_data_found THEN
        perrmsg:= 'Unable to save!';
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
  END assign_module_to_user;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE assign_branch_to_user(pid               IN cp_user_branch.id%TYPE,
                                  puser_id          IN "AspNetUsers"."Id"%TYPE,
                                  pbranch_id        IN cp_branch_info.branch_id%TYPE,
                                  pauth_status_id   IN cp_user_branch.auth_status_id%TYPE,
                                  pmake_by          IN cp_user_branch.make_by%TYPE,
                                  pmake_dt          IN cp_user_branch.make_dt%TYPE,
                                  pauth_1st_by      IN cp_user_branch.auth_1st_by%TYPE,
                                  pauth_1st_dt      IN cp_user_branch.auth_1st_dt%TYPE,
                                  pauth_2nd_by      IN cp_user_branch.auth_2nd_by%TYPE,
                                  pauth_2nd_dt      IN cp_user_branch.auth_2nd_dt%TYPE,
                                  presult           OUT cp_user_branch.id%TYPE,
                                  pstatuscode       OUT cp_user_branch.id%TYPE,
                                  perrmsg           OUT cp_module_info.module_name%TYPE
                                 ) IS
    
    v_user_id "AspNetUsers"."Id"%TYPE;
    v_result_count NUMBER(2) := 0;
    v_duplicate_count NUMBER(2) := 0;
    v_tbale_id cp_user_branch.branch_id%TYPE;
    BEGIN       
               
       find_userid_by_name_id(puser_id, v_user_id, perrmsg);
       
       SELECT COUNT(t.id)
         INTO v_result_count
         FROM cp_user_branch t
        WHERE t.user_id = v_user_id
          AND t.id = pid;     
       
       SELECT COUNT(t.id)
         INTO v_duplicate_count
         FROM cp_user_branch t
        WHERE t.user_id = v_user_id
          AND t.id = pid
          AND t.branch_id = pbranch_id;
       
       IF perrmsg IS NOT NULL THEN
          err.raise_error(perrmsg);
       END IF;
       
       IF v_duplicate_count != 0 THEN 
         pstatuscode := c_action_status_edt;
         <<exit_abort>>
         return;
       END IF;  
       
       IF v_result_count = 0 THEN
         SELECT LPAD(TO_NUMBER(NVL(MAX(ID),0)) + 1,5,0)
           INTO v_tbale_id  
           FROM cp_user_branch t;  
         
           INSERT 
             INTO cp_user_branch 
                ( id
                , branch_id
                , user_id
                , auth_status_id
                , make_by
                , make_dt
                , auth_1st_by
                , auth_1st_dt
                , auth_2nd_by
                , auth_2nd_dt
                )
          VALUES
                ( v_tbale_id
                , pbranch_id
                , v_user_id
                , pauth_status_id
                , pmake_by
                , systimestamp
                , pauth_1st_by
                , pauth_1st_dt
                , pauth_2nd_by
                , pauth_2nd_dt
                )RETURNING ROWID INTO presult;
                pstatuscode := c_action_status_add;
       /*ELSE
         IF pid IS NOT NULL THEN 
           SELECT t.id
             INTO v_tbale_id
             FROM cp_user_branch t
            WHERE t.id = pid; 
         ELSE
           SELECT t.id
             INTO v_tbale_id
             FROM cp_user_branch t
            WHERE t.user_id = v_user_id
              AND t.branch_id = pbranch_id;
         END IF;
          
           UPDATE cp_user_branch t 
              SET t.user_id = puser_id
                 , t.branch_id = pbranch_id
                 , auth_status_id = pauth_status_id
                 , auth_1st_by = pauth_1st_by
                 , auth_1st_dt = pauth_1st_dt
                 , auth_2nd_by = pauth_2nd_by
                 , auth_2nd_dt = pauth_2nd_dt
             WHERE t.id = v_tbale_id;
             pstatuscode := c_action_status_edt;*/
       END IF;
       --presult := v_tbale_id;
    EXCEPTION
      WHEN no_data_found THEN
        perrmsg:= 'Unable to save!';
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
  END assign_branch_to_user;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE grant_menu_to_user(pgrant_id         IN cp_user_grant_menu.grant_id%TYPE,
                               pgrant_type       IN cp_user_grant_menu_history.grant_type%TYPE,
                               puser_id          IN "AspNetUsers"."Id"%TYPE,
                               pmenu_id          IN cp_menu_master.menu_id%TYPE,
                               pactive           IN cp_user_grant_menu.active%TYPE,
                               pauth_status_id   IN cp_user_grant_menu.auth_status_id%TYPE,
                               pmake_by          IN cp_user_grant_menu.make_by%TYPE,
                               pmake_dt          IN cp_user_grant_menu.make_dt%TYPE,
                               pauth_1st_by      IN cp_user_grant_menu.auth_1st_by%TYPE,
                               pauth_1st_dt      IN cp_user_grant_menu.auth_1st_dt%TYPE,
                               pauth_2nd_by      IN cp_user_grant_menu.auth_2nd_by%TYPE,
                               pauth_2nd_dt      IN cp_user_grant_menu.auth_2nd_dt%TYPE,
                               perrmsg           OUT cp_menu_master.menu_title%TYPE,
                               pstatuscode       OUT cp_user_grant_menu.grant_id%TYPE,                              
                               presult           OUT cp_user_grant_menu.grant_id%TYPE
                               ) IS
    
    v_user_id "AspNetUsers"."Id"%TYPE;
    v_result_count NUMBER(2) := 0;
    v_remarks cp_user_grant_menu_history.remarks%TYPE;
    v_tbale_id cp_user_branch.branch_id%TYPE;
    v_tbale_id2 cp_user_branch.branch_id%TYPE;
    v_hist cp_user_grant_menu%rowtype;
    v_parent_menu_id cp_menu_master.parent_menu_id%TYPE;
    BEGIN       
               
       find_userid_by_name_id(puser_id, v_user_id, perrmsg);
       
       /*SELECT COUNT(t.grant_id)
         INTO v_result_count
         FROM cp_user_grant_menu t
        WHERE t.user_id = v_user_id
          AND t.menu_id = pmenu_id; */
                         
        SELECT m.parent_menu_id
          INTO v_parent_menu_id
          FROM cp_menu_master m
         WHERE m.menu_id = pmenu_id;     
       
       IF perrmsg IS NOT NULL THEN
          err.raise_error(perrmsg);
       END IF;
       
       IF pgrant_type = 'A' THEN
         SELECT LPAD(TO_NUMBER(NVL(MAX(t.grant_id),0)) + 1,5,0)
           INTO v_tbale_id  
           FROM cp_user_grant_menu t;  
         
           INSERT 
             INTO cp_user_grant_menu 
                ( grant_id
                , menu_id
                , user_id
                , active
                , auth_status_id
                , make_by
                , make_dt
                , auth_1st_by
                , auth_1st_dt
                , auth_2nd_by
                , auth_2nd_dt
                )
          VALUES
                ( v_tbale_id
                , pmenu_id
                , v_user_id
                , c_status_active
                , pauth_status_id
                , pmake_by
                , systimestamp
                , pauth_1st_by
                , pauth_1st_dt
                , pauth_2nd_by
                , pauth_2nd_dt
                )RETURNING ROWID INTO presult;
                
                --Adding Parent permission
                SELECT 
                 COUNT(t.menu_id)
                  INTO v_result_count
                  FROM cp_user_grant_menu t
                 WHERE t.menu_id = v_parent_menu_id
                   AND t.user_id= v_user_id;
                   
                IF v_result_count = 0 THEN
                  SELECT 
                   COUNT(t.menu_id)
                    INTO v_result_count
                    FROM cp_role_grant_menu t,
                         cp_user_module m
                   WHERE t.menu_id = v_parent_menu_id
                     AND m.module_id = t.module_id
                     AND m.user_id= v_user_id;
                END IF;  
                 
                IF v_result_count = 0 THEN
                   SELECT LPAD(TO_NUMBER(NVL(MAX(t.grant_id),0)) + 1,5,0)
                     INTO v_tbale_id2  
                     FROM cp_user_grant_menu t; 
                    INSERT 
                       INTO cp_user_grant_menu 
                          ( grant_id
                          , menu_id
                          , user_id
                          , active
                          , auth_status_id
                          , make_by
                          , make_dt
                          , auth_1st_by
                          , auth_1st_dt
                          , auth_2nd_by
                          , auth_2nd_dt
                          )
                    VALUES
                          ( v_tbale_id2
                          , v_parent_menu_id
                          , v_user_id
                          , c_status_active
                          , pauth_status_id
                          , pmake_by
                          , systimestamp
                          , pauth_1st_by
                          , pauth_1st_dt
                          , pauth_2nd_by
                          , pauth_2nd_dt
                          );
                    END IF;
                pstatuscode := c_action_status_add;
       ELSIF pgrant_type = 'D' THEN  
        SELECT *
          INTO v_hist
          FROM cp_user_grant_menu t
         WHERE t.user_id = v_user_id
           AND t.menu_id = pmenu_id;
                    
          UPDATE cp_user_grant_menu r
             SET r.auth_status_id = c_auth_status_unauthorized  
           WHERE r.grant_id = v_hist.grant_id
           RETURNING ROWID INTO presult; 
              
         pstatuscode := c_action_status_del;
       END IF;
       
       IF pstatuscode = 0 THEN
         v_remarks := 'Added';
       ELSE
         v_remarks := 'Deleted';
       END IF;

      ---- Create history 
      grant_menu_to_user_hist(phist_id => null,
                              pgrant_type => pgrant_type,
                              pgrant_id => nvl(v_tbale_id, v_hist.grant_id),
                              puser_id => v_user_id,
                              pmenu_id => pmenu_id,
                              pactive => pactive,
                              pauth_status_id => pauth_status_id,
                              pmake_by => pmake_by,
                              pmake_dt => pmake_dt,
                              pauth_by => pauth_1st_by,
                              pauth_dt => pauth_1st_dt, 
                              premarks => v_remarks
                              );
                  
                  
    EXCEPTION
      WHEN no_data_found THEN
        perrmsg:= 'Unable to save!';
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
  END grant_menu_to_user;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE grant_menu_to_user_d(paction_status IN NVARCHAR2,
                                 pmake_by       IN NVARCHAR2,
                                 pmake_dt       IN DATE,
                                 pauth_1st_by   IN NVARCHAR2,
                                 pauth_1st_dt   IN DATE,
                                 prowid         IN ROWID,
                                 pstatuscode    OUT NVARCHAR2,                              
                                 perrmsg        OUT NVARCHAR2)

    IS
   v_hist cp_user_grant_menu%rowtype;
   v_menu_hist cp_menu_master%rowtype;
   v_parent_menu_id cp_menu_master.parent_menu_id%TYPE;
   v_result_count NUMBER(2) := 0;
   BEGIN
     IF prowid IS NOT NULL THEN
        SELECT *
            INTO v_hist
            FROM cp_user_grant_menu t
           WHERE t.rowid = prowid;
            
           SELECT *
            INTO v_menu_hist
            FROM cp_menu_master t
           WHERE t.menu_id = v_hist.menu_id;
                     
            DELETE  
              FROM cp_user_grant_menu t 
             WHERE t.grant_id = v_hist.grant_id; 
             
             --Deleting Parent permission
                 SELECT 
                  COUNT(m.parent_menu_id)
                   INTO v_result_count
                   FROM cp_menu_master m,
                        cp_user_grant_menu t
                  WHERE m.parent_menu_id = v_menu_hist.parent_menu_id
                    AND t.user_id= v_hist.user_id
                    AND t.menu_id = m.menu_id;
                    
              IF v_result_count = 0 THEN
                DELETE  
                  FROM cp_user_grant_menu t 
                 WHERE t.menu_id = v_menu_hist.parent_menu_id
                   AND t.user_id= v_hist.user_id; 
              END IF;   
           pstatuscode := c_action_status_del;
         END IF;
    EXCEPTION
      WHEN no_data_found THEN
        perrmsg:= 'Unable to save!';
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);

   END grant_menu_to_user_d;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE grant_menu_to_user_hist(phist_id          IN cp_user_grant_menu_history.hist_id%TYPE,
                                    pgrant_type       IN cp_user_grant_menu_history.grant_type%TYPE,
                                    pgrant_id         IN cp_user_grant_menu.grant_id%TYPE,
                                    puser_id          IN "AspNetUsers"."Id"%TYPE,
                                    pmenu_id          IN cp_menu_master.menu_id%TYPE,
                                    pactive           IN cp_user_grant_menu.active%TYPE,
                                    pauth_status_id   IN cp_user_grant_menu_history.auth_status_id%TYPE,
                                    pmake_by          IN cp_user_grant_menu_history.make_by%TYPE,
                                    pmake_dt          IN cp_user_grant_menu_history.make_dt%TYPE,
                                    pauth_by          IN cp_user_grant_menu_history.auth_by%TYPE,
                                    pauth_dt          IN cp_user_grant_menu_history.auth_dt%TYPE,
                                    premarks          IN cp_user_grant_menu_history.remarks%TYPE
                                    ) IS
    
    v_user_id "AspNetUsers"."Id"%TYPE;
    v_result_count NUMBER(2) := 0;
    v_tbale_id cp_user_grant_menu_history.hist_id%TYPE;
    BEGIN   
          
       IF phist_id is null THEN
         SELECT LPAD(TO_NUMBER(NVL(MAX(t.grant_id),0)) + 1,5,0)
           INTO v_tbale_id  
           FROM cp_user_grant_menu_history t;  
         
           INSERT 
             INTO cp_user_grant_menu_history 
                ( hist_id 
                , grant_id
                , menu_id
                , user_id
                , active
                , auth_status_id
                , make_by
                , make_dt
                , auth_by
                , auth_dt
                , remarks
                )
          VALUES
                ( v_tbale_id
                , pgrant_id
                , pmenu_id
                , puser_id
                , pactive
                , pauth_status_id
                , pmake_by
                , systimestamp
                , pauth_by
                , pauth_dt
                , premarks
                );
       END IF;
  END grant_menu_to_user_hist;
  
  --------------------------------------------------------------------------------------------------------
  PROCEDURE create_api_access_history(pid          IN cp_api_access_history.id%TYPE,
                                      puser_name   IN cp_api_access_history.user_name%TYPE,
                                      pmodule_id    IN cp_api_access_history.module_id%TYPE,
                                      pmachine_id  IN cp_api_access_history.machine_id%TYPE,
                                      plocal_ip    IN cp_api_access_history.local_ip%TYPE,
                                      plocal_port  IN cp_api_access_history.local_port%TYPE,
                                      premote_ip   IN cp_api_access_history.remote_ip%TYPE,
                                      premote_port  IN cp_api_access_history.remote_port%TYPE,
                                      pbrowser_details IN cp_api_access_history.browser_details%TYPE,
                                      pquery_string IN cp_api_access_history.query_string%TYPE,                                 
                                      ppath_base    IN cp_api_access_history.path_base%TYPE,
                                      ppath         IN cp_api_access_history.path%TYPE,
                                      pmethod       IN cp_api_access_history.method%TYPE,
                                      phost         IN cp_api_access_history.host%TYPE,
                                      pstatus_code  IN cp_api_access_history.status_code%TYPE,
                                      pstatus_message IN cp_api_access_history.status_message%TYPE,
                                      pmake_dt        IN cp_api_access_history.make_dt%TYPE,
                                      perrmsg         OUT cp_api_access_history.query_string%TYPE,
                                      pstatuscode     OUT cp_api_access_history.status_code%TYPE,
                                      presult         OUT cp_api_access_history.id%TYPE)
    IS
      v_result_count NUMBER(2):= 0;
      v_hist_id NVARCHAR2(20):= 0;
    BEGIN
       
         
         SELECT LPAD(TO_NUMBER(NVL(MAX(ID),0)) + 1,10,0)
           INTO v_hist_id  
           FROM cp_api_access_history t; 
          
            INSERT 
              INTO cp_api_access_history 
              ( id       
              , user_name 
              , module_id   
              , machine_id
              , local_ip  
              , local_port     
              , remote_ip
              , remote_port
              , browser_details    
              , query_string     
              , path_base
              , path
              , method
              , host
              , status_code
              , status_message
              , make_dt
              )VALUES
              ( v_hist_id       
              , puser_name 
              , pmodule_id   
              , pmachine_id
              , plocal_ip  
              , plocal_port     
              , premote_ip
              , premote_port 
              , pbrowser_details   
              , pquery_string     
              , ppath_base
              , ppath
              , pmethod
              , phost
              , pstatus_code
              , pstatus_message
              , systimestamp
              );  
 
       presult := v_hist_id;
       perrmsg := 0;
  END create_api_access_history;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_api_access_histor(puser_name      IN cp_api_access_history.user_name%TYPE,
                                  presult_set_cur OUT SYS_REFCURSOR)
    IS
    BEGIN
       
         OPEN presult_set_cur FOR
         SELECT id       
              , user_name    
              , machine_id
              , local_ip  
              , local_port     
              , remote_ip
              , remote_port
              , browser_details    
              , query_string     
              , path_base
              , path
              , method
              , host
              , status_code
              , status_message
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt             
           FROM cp_api_access_history t;   
    
    EXCEPTION
      WHEN no_data_found THEN
        err.raise_error('DATA NOT FOUND');
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);     
            
  END get_api_access_histor;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_module_by_user(puser_id      IN cp_user_module.user_id%TYPE,
                               presult_set_cur OUT SYS_REFCURSOR) IS
    v_user_id cp_user_module.user_id%TYPE;
    perrmsg cp_user_module.user_id%TYPE;
    BEGIN
      
      find_userid_by_name_id(puser_id, v_user_id, perrmsg);
      
      IF puser_id IS NOT NULL THEN 
        OPEN presult_set_cur FOR
         SELECT t.module_id
              , t.module_name
              , u.permission_id permission_id
              , t.module_short_name
              , t.module_ui_ip
              , t.module_api_ip
              , t.module_nevigation_link
              , t.module_user_id
              , t.module_password
              , t.module_order
              , t.module_image
              , t.module_color_class
              , t.module_font_awesome
              , t.module_i_class
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
           FROM cp_module_info t,
                cp_user_module u
          WHERE t.module_id = u.module_id
            AND u.user_id = v_user_id
            AND t.auth_status_id = c_auth_status_authorized
            AND u.auth_status_id = c_auth_status_authorized
       ORDER BY t.module_id ASC;
      END IF;

    EXCEPTION
      WHEN no_data_found THEN
        err.raise_error('DATA NOT FOUND');
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
    END get_module_by_user;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_menu_by_user(puser_id      IN cp_user_module.user_id%TYPE,
                             pmodule_id    IN cp_user_module.module_id%TYPE,
                             presult_set_cur OUT SYS_REFCURSOR) IS
    v_user_id cp_user_module.user_id%TYPE;
    perrmsg cp_user_module.user_id%TYPE;
    BEGIN
      
      find_userid_by_name_id(puser_id, v_user_id, perrmsg);

      IF puser_id IS NOT NULL THEN 
        OPEN presult_set_cur FOR
         WITH SELECTED_MENU_LIST as
           (SELECT t.menu_id
                 , t.menu_title
                 , t.parent_menu_id
                 , c.menu_title parent_menu_name
                 , k.module_ui_ip
                 , k.module_api_ip
                 , t.navigate_url navigate_url
                 , t.menu_icon
                 , t.menu_image_url
                 , t.menu_order
                 , t.module_id
                 , t.auth_status_id
             FROM cp_user_module g,
                  cp_role_grant_menu m
            INNER JOIN cp_menu_master t
               ON (m.menu_id = t.menu_id)
              LEFT JOIN cp_menu_master c
               ON t.parent_menu_id = c.menu_id,
               cp_module_info k
            WHERE g.user_id = NVL(v_user_id, puser_id)
              AND t.module_id = pmodule_id
              AND g.module_id = pmodule_id
              AND m.role_id = g.role_id
              AND k.module_id = g.module_id
         UNION ALL  
            SELECT t.menu_id
                  , t.menu_title
                  , t.parent_menu_id
                  , c.menu_title parent_menu_name
                  , m.module_ui_ip
                  , m.module_api_ip
                  , t.navigate_url navigate_url
                  , t.menu_icon
                  , t.menu_image_url
                  , t.menu_order
                  , t.module_id
                  , t.auth_status_id
               FROM cp_user_grant_menu g
              INNER JOIN cp_menu_master t
                 ON (g.menu_id = t.menu_id)
               LEFT JOIN cp_menu_master c
                 ON t.parent_menu_id = c.menu_id,
                    cp_module_info m
              WHERE g.user_id = v_user_id
                AND t.module_id = pmodule_id
                AND m.module_id = pmodule_id
                ORDER BY menu_order, menu_id)
         SELECT p.menu_id
              , p.menu_title
              , p.parent_menu_id
              , p.parent_menu_name
              , p.module_ui_ip
              , p.module_api_ip
              , p.navigate_url
              , p.menu_icon
              , p.menu_image_url
              , p.menu_order
              , p.module_id
              , p.auth_status_id
           FROM SELECTED_MENU_LIST p;
      END IF;

    EXCEPTION
      WHEN no_data_found THEN
        err.raise_error('DATA NOT FOUND');
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
    END get_menu_by_user;
  --------------------------------------------------------------------------------------------------------    
  PROCEDURE get_user_department(pid      IN cp_user_department.id%TYPE,
                                puser_id IN cp_user_department.user_id %TYPE,
                                presult_set_cur OUT SYS_REFCURSOR) IS

    v_user_id cp_user_module.user_id%TYPE;
    perrmsg cp_user_module.user_id%TYPE;
    BEGIN 
      find_userid_by_name_id(puser_id, v_user_id, perrmsg);
      
      IF pid IS NOT NULL OR v_user_id IS NOT NULL THEN
        OPEN presult_set_cur FOR
          SELECT t.id permission_id
               , t.id 
               , d.department_name
               , d.short_name
               , d.auth_status_id
               , t.make_by
               , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
               , t.auth_1st_by
               , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
               , t.auth_2nd_by
               , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt                
            FROM cp_user_department t
               , cp_department_info d
           WHERE t.id = nvl(pid, t.id)
             AND t.user_id = NVL(v_user_id,t.user_id)
             AND t.department_id = d.id
             AND t.auth_status_id = c_auth_status_authorized
         ORDER BY d.department_name ASC;
       ELSE 
        OPEN presult_set_cur FOR
         SELECT t.id permission_id
               , t.id 
               , d.department_name
               , d.short_name
               , d.auth_status_id
               , t.make_by
               , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
               , t.auth_1st_by
               , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
               , t.auth_2nd_by
               , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt                
            FROM cp_user_department t
               , cp_department_info d
           WHERE t.department_id = d.id
             AND t.auth_status_id = c_auth_status_authorized
         ORDER BY d.department_name ASC;
       END IF;

    EXCEPTION
      WHEN no_data_found THEN
        err.raise_error('DATA NOT FOUND');
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
  END get_user_department;
  --------------------------------------------------------------------------------------------------------    
  PROCEDURE get_user_designation(pid      IN cp_user_designation.id%TYPE,
                                 puser_id IN cp_user_designation.user_id %TYPE,
                                 presult_set_cur OUT SYS_REFCURSOR) IS

    v_user_id cp_user_module.user_id%TYPE;
    perrmsg cp_user_module.user_id%TYPE;
    BEGIN 
      find_userid_by_name_id(puser_id, v_user_id, perrmsg);
      
      IF pid IS NOT NULL OR v_user_id IS NOT NULL THEN
        OPEN presult_set_cur FOR
          SELECT t.id permission_id
               , t.id 
               , d.designation_name
               , d.short_name
               , d.grade
               , d.auth_status_id
               , t.make_by
               , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
               , t.auth_1st_by
               , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
               , t.auth_2nd_by
               , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt                
            FROM cp_user_designation t
               , cp_employee_designation d
           WHERE t.id = nvl(pid, t.id)
             AND t.user_id = NVL(v_user_id,t.user_id)
             AND t.designation_id = d.id
             AND t.auth_status_id = c_auth_status_authorized
         ORDER BY d.designation_name ASC;
       ELSE 
        OPEN presult_set_cur FOR
         SELECT t.id permission_id
               , t.id 
               , d.designation_name
               , d.short_name
               , d.auth_status_id
               , t.make_by
               , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
               , t.auth_1st_by
               , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
               , t.auth_2nd_by
               , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt                
            FROM cp_user_designation t
               , cp_employee_designation d
           WHERE t.designation_id = d.id
             AND t.auth_status_id = c_auth_status_authorized
         ORDER BY d.designation_name ASC;
       END IF;

    EXCEPTION
      WHEN no_data_found THEN
        err.raise_error('DATA NOT FOUND');
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
  END get_user_designation;
  --------------------------------------------------------------------------------------------------------    
  PROCEDURE get_user_branch_info(pid      IN cp_branch_info.branch_id%TYPE,
                                 puser_id IN cp_user_branch.user_id %TYPE,
                                 presult_set_cur OUT SYS_REFCURSOR) IS

    v_user_id cp_user_module.user_id%TYPE;
    perrmsg cp_user_module.user_id%TYPE;
    BEGIN 
      find_userid_by_name_id(puser_id, v_user_id, perrmsg);
      
      IF pid IS NOT NULL OR v_user_id IS NOT NULL THEN
        OPEN presult_set_cur FOR
           SELECT t.id  permission_id
                , c.branch_id
                , c.branch_name
                , c.branch_short_name
                , TO_CHAR(c.branch_open_dt,'DD/MM/YYYY') branch_open_dt 
                , c.branch_closed_flag
                , TO_CHAR(c.branch_closed_dt,'DD/MM/YYYY') branch_closed_dt 
                , c.address1
                , c.address2
                , c.thana_id
                , c.city_id
                , c.district_id
                , c.state_id
                , c.zip_code
                , c.mobile_no
                , c.phone_no
                , c.fax
                , c.email
                , c.auth_status_id
                , c.make_by
                , TO_CHAR(c.make_dt,'DD/MM/YYYY') make_dt
                , c.auth_1st_by
                , TO_CHAR(c.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
                , c.auth_2nd_by
                , TO_CHAR(c.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt                
            FROM cp_user_branch t
               , cp_branch_info c
           WHERE t.id = nvl(pid, t.id)
             AND t.user_id = NVL(v_user_id,t.user_id)
             AND t.branch_id = c.branch_id
             AND t.auth_status_id = c_auth_status_authorized
         ORDER BY c.branch_name ASC;
       ELSE 
        OPEN presult_set_cur FOR
         SELECT t.id  permission_id
                , c.branch_id
                , c.branch_name
                , c.branch_short_name
                , c.branch_open_dt
                , c.branch_closed_flag
                , c.branch_closed_dt
                , c.address1
                , c.address2
                , c.thana_id
                , c.city_id
                , c.district_id
                , c.state_id
                , c.zip_code
                , c.mobile_no
                , c.phone_no
                , c.fax
                , c.email
                , c.auth_status_id
                , c.make_by
                , TO_CHAR(c.make_dt,'DD/MM/YYYY') make_dt
                , c.auth_1st_by
                , TO_CHAR(c.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
                , c.auth_2nd_by
                , TO_CHAR(c.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt                
            FROM cp_user_branch t,
                 cp_branch_info c
           WHERE t.branch_id = c.branch_id
             AND t.auth_status_id = c_auth_status_authorized
         ORDER BY c.branch_id ASC;
       END IF;

    EXCEPTION
      WHEN no_data_found THEN
        err.raise_error('DATA NOT FOUND');
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
  END get_user_branch_info;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE unlock_user(puser_id     IN "AspNetUsers"."UserName"%TYPE,
                        pmake_by     IN "AspNetUsers"."MakeBy"%TYPE,                                       
                        presult      OUT cp_menu_master.menu_id%TYPE,
                        pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                        perrmsg      OUT cp_menu_master.menu_title%TYPE)
      IS
         v_user_id "AspNetUsers"."UserName"%TYPE;
      BEGIN
         
         find_userid_by_name_id(puser_id, v_user_id, perrmsg);

             
          UPDATE "AspNetUsers" t 
             SET t."LockoutEnd" = null
               , t."LockoutEnabled" = 0
               , t."AccessFailedCount" = 0
             WHERE t."Id" = v_user_id;
         
       EXCEPTION
         WHEN NO_data_found THEN
              perrmsg := 'NO Data Found!';
  END unlock_user;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE grant_menu_to_role(pgrant_id         IN cp_role_grant_menu.grant_id%TYPE,
                               pgrant_type       IN cp_role_grant_menu_history.grant_type%TYPE,
                               prole_id          IN cp_role_grant_menu.role_id%TYPE,
                               pmodule_id        IN cp_role_grant_menu.module_id%TYPE,
                               pmenu_id          IN cp_role_grant_menu.menu_id%TYPE,
                               pactive           IN cp_role_grant_menu.active%TYPE,
                               pauth_status_id   IN cp_role_grant_menu.auth_status_id%TYPE,
                               pmake_by          IN cp_role_grant_menu.make_by%TYPE,
                               pmake_dt          IN cp_role_grant_menu.make_dt%TYPE,
                               pauth_1st_by      IN cp_role_grant_menu.auth_1st_by%TYPE,
                               pauth_1st_dt      IN cp_role_grant_menu.auth_1st_dt%TYPE,
                               pauth_2nd_by      IN cp_role_grant_menu.auth_2nd_by%TYPE,
                               pauth_2nd_dt      IN cp_role_grant_menu.auth_2nd_dt%TYPE,
                               perrmsg           OUT cp_role_grant_menu.grant_id%TYPE,
                               pstatuscode       OUT cp_role_grant_menu.grant_id%TYPE,                              
                               presult           OUT cp_role_grant_menu.grant_id%TYPE
                               ) IS
    
    v_user_id "AspNetUsers"."Id"%TYPE;
    v_result_count NUMBER(2) := 0;
    v_remarks cp_role_grant_menu_history.remarks%TYPE;
    v_tbale_id cp_user_branch.branch_id%TYPE;
    v_tbale_id2 cp_user_branch.branch_id%TYPE;
    v_hist cp_role_grant_menu%rowtype;
    v_parent_menu_id cp_menu_master.parent_menu_id%TYPE;
    BEGIN                         
        SELECT m.parent_menu_id
          INTO v_parent_menu_id
          FROM cp_menu_master m
         WHERE m.menu_id = pmenu_id;     
       
       IF perrmsg IS NOT NULL THEN
          err.raise_error(perrmsg);
       END IF;
       
       IF pgrant_type = 'A' THEN
         SELECT LPAD(TO_NUMBER(NVL(MAX(t.grant_id),0)) + 1,5,0)
           INTO v_tbale_id  
           FROM cp_role_grant_menu t;  
         
           INSERT 
             INTO cp_role_grant_menu 
                ( grant_id
                , menu_id
                , role_id
                , module_id
                , active
                , auth_status_id
                , make_by
                , make_dt
                , auth_1st_by
                , auth_1st_dt
                , auth_2nd_by
                , auth_2nd_dt
                )
          VALUES
                ( v_tbale_id
                , pmenu_id
                , prole_id
                , pmodule_id
                , c_status_active
                , pauth_status_id
                , pmake_by
                , systimestamp
                , pauth_1st_by
                , pauth_1st_dt
                , pauth_2nd_by
                , pauth_2nd_dt
                )RETURNING ROWID INTO presult;
                
                --Adding Parent permission
                SELECT 
                 COUNT(t.menu_id)
                  INTO v_result_count
                  FROM cp_role_grant_menu t
                 WHERE t.menu_id = v_parent_menu_id
                   AND t.role_id= prole_id;
                
                IF v_result_count = 0 THEN
                  SELECT 
                   COUNT(t.menu_id)
                    INTO v_result_count
                    FROM cp_user_grant_menu t
                   WHERE t.menu_id = v_parent_menu_id
                     AND t.user_id= v_user_id;
                END IF; 
                 
                IF v_result_count = 0 THEN
                   SELECT LPAD(TO_NUMBER(NVL(MAX(t.grant_id),0)) + 1,5,0)
                     INTO v_tbale_id2  
                     FROM cp_role_grant_menu t; 
                    INSERT 
                       INTO cp_role_grant_menu 
                          ( grant_id
                          , menu_id
                          , role_id
                          , module_id
                          , active
                          , auth_status_id
                          , make_by
                          , make_dt
                          , auth_1st_by
                          , auth_1st_dt
                          , auth_2nd_by
                          , auth_2nd_dt
                          )
                    VALUES
                          ( v_tbale_id2
                          , v_parent_menu_id
                          , prole_id
                          , pmodule_id
                          , c_status_active
                          , pauth_status_id
                          , pmake_by
                          , systimestamp
                          , pauth_1st_by
                          , pauth_1st_dt
                          , pauth_2nd_by
                          , pauth_2nd_dt
                          );
                    END IF;
                pstatuscode := c_action_status_add;
       ELSIF pgrant_type = 'D' THEN  
          
          SELECT *
            INTO v_hist
            FROM cp_role_grant_menu t
           WHERE t.role_id = prole_id
             AND t.module_id = pmodule_id
             AND t.menu_id = pmenu_id;
                    
          UPDATE cp_role_grant_menu r
             SET r.auth_status_id = c_auth_status_unauthorized  
           WHERE r.grant_id = v_hist.grant_id
           RETURNING ROWID INTO presult; 
              
         pstatuscode := c_action_status_del;
       END IF;
       
       IF pstatuscode = 0 THEN
         v_remarks := 'Added';
       ELSE
         v_remarks := 'Deleted';
       END IF;

      ---- Create history 
      grant_menu_to_role_hist(phist_id => null,
                              pgrant_type => pgrant_type,
                              pgrant_id => nvl(v_tbale_id, v_hist.grant_id),
                              prole_id => prole_id,
                              pmodule_id => pmodule_id,
                              pmenu_id => pmenu_id,
                              pactive => pactive,
                              pauth_status_id => pauth_status_id,
                              pmake_by => pmake_by,
                              pmake_dt => pmake_dt,
                              pauth_by => pauth_1st_by,
                              pauth_dt => pauth_1st_dt, 
                              premarks => v_remarks
                              );
                  
                  
    EXCEPTION
      WHEN no_data_found THEN
        perrmsg:= 'Unable to save!';
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
  END grant_menu_to_role;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE grant_menu_to_role_d(paction_status IN NVARCHAR2,
                                 pmake_by       IN NVARCHAR2,
                                 pmake_dt       IN DATE,
                                 pauth_1st_by   IN NVARCHAR2,
                                 pauth_1st_dt   IN DATE,
                                 prowid         IN ROWID,
                                 pstatuscode    OUT NVARCHAR2,                              
                                 perrmsg        OUT NVARCHAR2)

    IS
   v_hist cp_role_grant_menu%rowtype;
   v_menu_hist cp_menu_master%rowtype;
   v_parent_menu_id cp_menu_master.parent_menu_id%TYPE;
   v_result_count NUMBER(2) := 0;
   BEGIN
     IF prowid IS NOT NULL THEN
          SELECT *
            INTO v_hist
            FROM cp_role_grant_menu t
           WHERE t.rowid = prowid;
            
           SELECT *
            INTO v_menu_hist
            FROM cp_menu_master t
           WHERE t.menu_id = v_hist.menu_id;
                         
            DELETE  
              FROM cp_role_grant_menu t 
             WHERE t.grant_id = v_hist.grant_id;              
                
             --Deleting Parent permission
                 SELECT 
                  COUNT(m.parent_menu_id)
                   INTO v_result_count
                   FROM cp_menu_master m,
                        cp_role_grant_menu t
                  WHERE m.parent_menu_id = v_menu_hist.parent_menu_id
                    AND t.role_id= v_hist.role_id
                    AND t.menu_id = m.menu_id;
                    
              IF v_result_count = 0 THEN
                DELETE  
                  FROM cp_role_grant_menu t 
                 WHERE t.menu_id = v_menu_hist.parent_menu_id
                   AND t.role_id= v_hist.role_id; 
              END IF;   
           pstatuscode := c_action_status_del;
         END IF;
    EXCEPTION
      WHEN no_data_found THEN
        perrmsg:= 'Unable to save!';
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);

   END grant_menu_to_role_d;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE grant_menu_to_role_hist(phist_id          IN cp_role_grant_menu_history.hist_id%TYPE,
                                    pgrant_type       IN cp_role_grant_menu_history.grant_type%TYPE,
                                    pgrant_id         IN cp_role_grant_menu_history.grant_id%TYPE,
                                    prole_id          IN cp_role_grant_menu_history.role_id%TYPE,
                                    pmodule_id        IN cp_role_grant_menu_history.module_id%TYPE,
                                    pmenu_id          IN cp_role_grant_menu_history.menu_id%TYPE,
                                    pactive           IN cp_role_grant_menu_history.active%TYPE,
                                    pauth_status_id   IN cp_role_grant_menu_history.auth_status_id%TYPE,
                                    pmake_by          IN cp_role_grant_menu_history.make_by%TYPE,
                                    pmake_dt          IN cp_role_grant_menu_history.make_dt%TYPE,
                                    pauth_by          IN cp_role_grant_menu_history.auth_by%TYPE,
                                    pauth_dt          IN cp_role_grant_menu_history.auth_dt%TYPE,
                                    premarks          IN cp_role_grant_menu_history.remarks%TYPE
                                    ) IS
    
    v_user_id "AspNetUsers"."Id"%TYPE;
    v_result_count NUMBER(2) := 0;
    v_tbale_id cp_role_grant_menu_history.hist_id%TYPE;
    BEGIN   
          
       IF phist_id is null THEN
         SELECT LPAD(TO_NUMBER(NVL(MAX(t.grant_id),0)) + 1,5,0)
           INTO v_tbale_id  
           FROM cp_role_grant_menu_history t;  
         
           INSERT 
             INTO cp_role_grant_menu_history 
                ( hist_id 
                , grant_id
                , menu_id
                , role_id
                , module_id
                , active
                , auth_status_id
                , make_by
                , make_dt
                , auth_by
                , auth_dt
                , remarks
                )
          VALUES
                ( v_tbale_id
                , pgrant_id
                , pmenu_id
                , prole_id
                , pmodule_id
                , pactive
                , pauth_status_id
                , pmake_by
                , systimestamp
                , pauth_by
                , pauth_dt
                , premarks
                );
       END IF;
  END grant_menu_to_role_hist;
  --------------------------------------------------------------------------------------------------------
  /*******************************************************************************************************
  *                                                                                                      *
  *                  Menu Master Information Table - Insert, Update, Delete                              *
  *                                                                                                      *
  *******************************************************************************************************/
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_menu_master_info(pmenu_id      IN cp_menu_master.menu_id%TYPE,
                                 pmenu_title   IN cp_menu_master.menu_title%TYPE,
                                 presult_set_cur OUT SYS_REFCURSOR) IS

    BEGIN

      IF pmenu_id IS NOT NULL THEN 
        OPEN presult_set_cur FOR
         SELECT t.menu_id
              , t.menu_title
              , t.parent_menu_id
              , n.menu_title parent_menu_name
              , t.navigate_url
              , t.menu_icon
              , t.menu_image_url
              , t.menu_order
              , t.module_id
              , m.module_name
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
           FROM cp_menu_master t,
                cp_module_info m,
                cp_menu_master n
          WHERE t.menu_id = pmenu_id
            AND t.auth_status_id = c_auth_status_authorized
            AND t.module_id = m.module_id
            AND n.menu_id = t.parent_menu_id;

      ELSIF pmenu_title IS NOT NULL THEN
        OPEN presult_set_cur FOR
         SELECT t.menu_id
              , t.menu_title
              , t.parent_menu_id              
              , n.menu_title parent_menu_name
              , t.navigate_url
              , t.menu_icon
              , t.menu_image_url
              , t.menu_order
              , t.module_id
              , m.module_name
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt                  
             FROM cp_menu_master t,
                  cp_module_info m,
                  cp_menu_master n
            WHERE t.menu_title = pmenu_title
              AND t.module_id = m.module_id
              AND n.menu_id = t.parent_menu_id
              AND t.auth_status_id = c_auth_status_authorized;
      ELSE 
        OPEN presult_set_cur FOR
        SELECT t.menu_id
              , t.menu_title
              , t.parent_menu_id               
              , n.menu_title parent_menu_name
              , t.navigate_url
              , t.menu_icon
              , t.menu_image_url
              , t.menu_order
              , t.module_id
              , m.module_name
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
           FROM cp_menu_master t      
      LEFT JOIN cp_menu_master n
             ON t.parent_menu_id = n.menu_id,
                cp_module_info m
          WHERE t.auth_status_id = c_auth_status_authorized
            AND t.module_id = m.module_id
       ORDER BY t.menu_order, t.module_id , t.parent_menu_id ASC;
      END IF;

    EXCEPTION
      WHEN no_data_found THEN
        err.raise_error('DATA NOT FOUND');
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
    END get_menu_master_info;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE create_update_menu_master_info(pmodule_id        IN cp_menu_master.module_id%TYPE,
                                           pmenu_id          IN cp_menu_master.menu_id%TYPE,
                                           pmenu_title       IN cp_menu_master.menu_title%TYPE,
                                           pparent_menu_id   IN cp_menu_master.parent_menu_id%TYPE,
                                           pnavigate_url     IN cp_menu_master.navigate_url%TYPE,
                                           pmenu_icon        IN cp_menu_master.menu_icon%TYPE,
                                           pmenu_image_url   IN cp_menu_master.menu_image_url%TYPE,
                                           pmenu_order       IN cp_menu_master.menu_order%TYPE,                                 
                                           pauth_status_id   IN cp_menu_master.auth_status_id%TYPE,
                                           pmake_by     IN cp_menu_master.make_by%TYPE,
                                           pmake_dt     IN cp_menu_master.make_dt%TYPE,
                                           pauth_1st_by IN cp_menu_master.auth_1st_by%TYPE,
                                           pauth_1st_dt IN cp_menu_master.auth_1st_dt%TYPE,
                                           pauth_2nd_by IN cp_menu_master.auth_2nd_by%TYPE,
                                           pauth_2nd_dt IN cp_menu_master.auth_2nd_dt%TYPE,
                                           presult      OUT cp_menu_master.menu_id%TYPE,
                                           pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                                           perrmsg      OUT cp_menu_master.menu_title%TYPE)
    IS
      v_result_count NUMBER(2):= 0;
      v_menu_id NVARCHAR2(20):= 0;
    BEGIN
       
        SELECT COUNT(t.menu_id)
          INTO v_result_count
          FROM cp_menu_master t
         WHERE t.menu_id = pmenu_id;
       
        IF v_result_count = 0 THEN 
          SELECT COUNT(t.menu_id)
            INTO v_result_count
            FROM cp_menu_master t
           WHERE t.menu_title = pmenu_title;
        END IF;         
         
         IF v_result_count = 0 THEN
           SELECT 'MNU' || LPAD(TO_NUMBER(NVL(SUBSTR(TO_CHAR(MAX(t.menu_id)),
                  (LENGTH(TO_CHAR(MAX(t.menu_id))) - 2),
                   LENGTH(TO_CHAR(MAX(t.menu_id)))),0)) + 1,7,0)
             INTO v_menu_id  
             FROM cp_menu_master t;  
          
            INSERT 
              INTO cp_menu_master 
              ( menu_id       
              , menu_title    
              , parent_menu_id
              , navigate_url  
              , menu_icon     
              , menu_image_url
              , menu_order    
              , module_id     
              , auth_status_id
              , make_by
              , make_dt
              , auth_1st_by
              , auth_1st_dt
              , auth_2nd_by
              , auth_2nd_dt
              )VALUES
              ( v_menu_id
              , pmenu_title
              , pparent_menu_id
              , pnavigate_url
              , pmenu_icon
              , pmenu_image_url
              , pmenu_order
              , pmodule_id
              , pauth_status_id
              , pmake_by
              , SYSDATE
              , pauth_1st_by
              , pauth_1st_dt
              , pauth_2nd_by
              , pauth_2nd_dt
              );  
              pstatuscode := c_action_status_add;                        
         ELSE
            UPDATE cp_menu_master t 
               SET menu_id = pmenu_id   
                 , menu_title = pmenu_title    
                 , parent_menu_id = pparent_menu_id
                 , navigate_url = pnavigate_url
                 , menu_icon = pmenu_icon    
                 , menu_image_url = pmenu_image_url
                 , menu_order = pmenu_order  
                 , module_id = pmodule_id    
                 , auth_status_id = pauth_status_id
                 , make_by = pmake_by
                 , make_dt = systimestamp
                 , auth_1st_by = pauth_1st_by
                 , auth_1st_dt = pauth_1st_dt
                 , auth_2nd_by = pauth_2nd_by
                 , auth_2nd_dt = pauth_2nd_dt
             WHERE t.menu_id = pmenu_id;  
              pstatuscode := c_action_status_edt;
                v_menu_id :=  pmenu_id;  
         END IF; 
      
       presult := v_menu_id;
       
     EXCEPTION
       WHEN NO_data_found THEN
            perrmsg := 'NO Data Found!';
  END create_update_menu_master_info;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE delete_menu_master_info(pmenu_id     IN cp_menu_master.menu_id%TYPE,
                                    pmenu_title  IN cp_menu_master.menu_title%TYPE,
                                    pmake_by  IN cp_menu_master.make_by%TYPE,                                       
                                    presult      OUT cp_menu_master.module_id%TYPE,
                                    pstatuscode  OUT cp_menu_master.module_id%TYPE,
                                    perrmsg      OUT cp_menu_master.menu_title%TYPE)
      IS
        v_result_count NUMBER(2):= 0;
        v_menu_info cp_menu_master%ROWTYPE;
      BEGIN
         
          SELECT t.*
            INTO v_menu_info
            FROM cp_menu_master t
           WHERE t.menu_id = NVL(pmenu_id, t.menu_id)
             AND t.menu_title  = NVL(pmenu_title, t.menu_title );
             
           UPDATE cp_menu_master t 
             SET t.auth_status_id = c_auth_status_unauthorized
               , t.make_by = pmake_by
               , t.make_dt = systimestamp
           WHERE t.menu_id = NVL(pmenu_id, t.menu_id)
             AND t.menu_title  = NVL(pmenu_title, t.menu_title );
          /*DELETE 
            FROM cp_menu_master t
           WHERE t.menu_id = NVL(pmenu_id, t.menu_id)
             AND t.menu_title  = NVL(pmenu_title, t.menu_title );*/
          
          IF v_menu_info.menu_id IS NULL THEN
             presult := null;
          ELSE
             presult := v_menu_info.menu_id;
             pstatuscode := c_action_status_del;
          END IF;
         
       EXCEPTION
         WHEN NO_data_found THEN
              perrmsg := 'NO Data Found!';
  END delete_menu_master_info;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_user_menu(puser_id     IN cp_user_module.user_id%TYPE,
                          pmodule_id   IN cp_user_module.module_id%TYPE,
                          perrmsg      OUT cp_menu_master.menu_title%TYPE,
                          presult_set_cur  OUT SYS_REFCURSOR) IS
   v_user_id "AspNetUsers"."Id"%TYPE;
   BEGIN
     
      find_userid_by_name_id(puser_id, v_user_id, perrmsg);
   
      OPEN presult_set_cur FOR
         WITH SELECTED_MENU_LIST as
           (SELECT t.menu_id
                 , t.menu_title
                 , t.parent_menu_id
                 , t.navigate_url
                 , t.menu_icon
                 , t.menu_image_url
                 , t.menu_order
                 , t.module_id
                 , t.auth_status_id
                 , t.make_by
                 , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
                 , t.auth_1st_by
                 , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
                 , t.auth_2nd_by
                 , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt  
             FROM cp_user_module g,
                  cp_role_grant_menu m
            INNER JOIN cp_menu_master t
               ON (m.menu_id = t.menu_id)
            WHERE g.user_id = NVL(v_user_id, puser_id)
              AND t.module_id = pmodule_id
              AND g.module_id = pmodule_id
              AND m.role_id = g.role_id
         UNION ALL            
           SELECT t.menu_id
                , t.menu_title
                , t.parent_menu_id
                , t.navigate_url
                , t.menu_icon
                , t.menu_image_url
                , t.menu_order
                , t.module_id
                , t.auth_status_id
                , t.make_by
                , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
                , t.auth_1st_by
                , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
                , t.auth_2nd_by
                , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt  
             FROM cp_user_grant_menu g
            INNER JOIN cp_menu_master t
               ON (g.menu_id = t.menu_id)
            INNER JOIN cp_user_module d
               ON (t.module_id = d.module_id)
            WHERE g.user_id = NVL(v_user_id, puser_id)
              AND t.module_id = pmodule_id
              AND d.module_id = pmodule_id
              AND g.user_id = NVL(v_user_id, puser_id)
            ORDER BY menu_order, menu_id)
         SELECT p.menu_id
              , p.menu_title
              , p.parent_menu_id
              , p.navigate_url
              , p.menu_icon
              , p.menu_image_url
              , p.menu_order
              , p.module_id
              , p.auth_status_id
              , p.make_by
              , p.make_dt,'DD/MM/YYYY' make_dt
              , p.auth_1st_by
              , p.auth_1st_dt,'DD/MM/YYYY' auth_1st_dt
              , p.auth_2nd_by
              , p.auth_2nd_dt,'DD/MM/YYYY' auth_2nd_dt
           FROM SELECTED_MENU_LIST p;  
      <<exit_abort>>
      NULL;
   END get_user_menu;  
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_unassigned_menu_list(puser_id     IN cp_user_module.user_id%TYPE,
                                     pmodule_id   IN cp_user_module.module_id%TYPE,
                                     perrmsg      OUT cp_menu_master.menu_title%TYPE,
                                     presult_set_cur  OUT SYS_REFCURSOR) IS
   v_user_id "AspNetUsers"."Id"%TYPE;
   BEGIN
     
      find_userid_by_name_id(puser_id, v_user_id, perrmsg);
   
      OPEN presult_set_cur FOR
         SELECT t.menu_id
              , t.menu_title
              , t.parent_menu_id
              , t2.menu_title parent_menu_name
              , t.navigate_url
              , t.menu_icon
              , t.menu_image_url
              , t.menu_order
              , t.module_id
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt  
            FROM cp_menu_master t,
                 cp_menu_master t2
            WHERE t.module_id = pmodule_id
            AND t.parent_menu_id = t2.menu_id
            AND (t.menu_id, t.parent_menu_id) not in (SELECT m.menu_id, 
                                                             d.parent_menu_id 
                                                        FROM cp_user_grant_menu m, 
                                                             cp_menu_master d 
                                                       WHERE m.menu_id = d.menu_id 
                                                         AND m.user_id= v_user_id
                                                    UNION ALL
                                                        SELECT m.menu_id, 
                                                               t.parent_menu_id 
                                                          FROM  cp_user_module g,
                                                                cp_role_grant_menu m
                                                          INNER JOIN cp_menu_master t
                                                             ON (m.menu_id = t.menu_id)
                                                          WHERE g.user_id = NVL(v_user_id, puser_id)
                                                            AND t.module_id = pmodule_id
                                                            AND g.module_id = pmodule_id
                                                            AND m.role_id = g.role_id)
            ORDER BY t.menu_order, t.menu_id;
      <<exit_abort>>
      NULL;
   END get_unassigned_menu_list;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_unassigned_menu_list_to_role(prole_id     IN cp_application_roles.role_id%TYPE,
                                     pmodule_id   IN cp_user_module.module_id%TYPE,
                                     perrmsg      OUT cp_menu_master.menu_title%TYPE,
                                     presult_set_cur  OUT SYS_REFCURSOR) IS
   v_user_id "AspNetUsers"."Id"%TYPE;
   BEGIN  
      OPEN presult_set_cur FOR
         SELECT t.menu_id
              , t.menu_title
              , t.parent_menu_id
              , t2.menu_title parent_menu_name
              , t.navigate_url
              , t.menu_icon
              , t.menu_image_url
              , t.menu_order
              , t.module_id
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt  
            FROM cp_application_roles r,
                 cp_menu_master t,
                 cp_menu_master t2
            WHERE r.module_id = t.module_id
              AND r.role_id = prole_id
              AND r.module_id = pmodule_id
              AND t.parent_menu_id = t2.menu_id
              AND (t.menu_id, t.parent_menu_id) not in (SELECT m.menu_id, 
                                                                 t.parent_menu_id 
                                                            FROM  cp_role_grant_menu m
                                                            INNER JOIN cp_menu_master t
                                                               ON (m.menu_id = t.menu_id)
                                                            WHERE m.module_id = pmodule_id
                                                              AND t.module_id = m.module_id
                                                              AND m.role_id = prole_id)
            ORDER BY t.menu_order, t.menu_id;
      <<exit_abort>>
      NULL;
   END get_unassigned_menu_list_to_role;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_menu_list_by_role(pmodule_id     IN cp_application_roles.module_id%TYPE,
                                  prole_id   IN cp_application_roles.role_id%TYPE,
                                  presult_set_cur OUT SYS_REFCURSOR) IS

    BEGIN
      
        OPEN presult_set_cur FOR
         SELECT t.menu_id
              , t.menu_title
              , t.parent_menu_id
              , n.menu_title parent_menu_name
              , t.navigate_url
              , t.menu_icon
              , t.menu_image_url
              , t.menu_order
              , t.module_id
              , m.module_name
              , t.auth_status_id
              , t.make_by
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
           FROM cp_menu_master t,
                cp_application_roles r,
                cp_role_grant_menu g,
                cp_module_info m,
                cp_menu_master n
          WHERE g.role_id = r.role_id
            AND t.menu_id = g.menu_id
            AND r.module_id = pmodule_id
            AND r.role_id   = prole_id
            AND r.module_id = m.module_id
            AND t.auth_status_id = c_auth_status_authorized
            AND t.module_id = m.module_id
            AND n.menu_id = t.parent_menu_id;
            
    EXCEPTION
      WHEN no_data_found THEN
        err.raise_error('DATA NOT FOUND');
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
    END get_menu_list_by_role;
  --------------------------------------------------------------------------------------------------------
  /*******************************************************************************************************
  *                                                                                                      *
  *                  Users Profile Table - Insert, Update, Delete                              *
  *                                                                                                      *
  *******************************************************************************************************/
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_users_profile_info(puser_id      IN cp_users_profile.user_id%TYPE,
                                   presult_set_cur OUT SYS_REFCURSOR) IS

    v_user_id "AspNetUsers"."Id"%TYPE;
    perrmsg   "AspNetUsers"."Id"%TYPE;
    BEGIN
      IF puser_id IS NOT NULL THEN 
        find_userid_by_name_id(puser_id, v_user_id, perrmsg);
        OPEN presult_set_cur FOR
         SELECT u."Id" user_id
              , t.permanent_address
              , u."UserName" user_name
              , u."FirstName" first_name
              , u."LastName" last_name
              , u."FirstName" || ' ' ||u."LastName" full_name
              , t.present_address
              , t.phone_number
              , t.fathers_name
              , t.mothers_name
              , t.spouse_name
              , t.emergency_contact_number
              , t.blood_group
              , t.nid
              , u."Email" email
              , TO_CHAR(u."LockoutEnd", 'YYYY-MM-DD HH24:MI:SS') lockoutend
              , u."LockoutEnabled" lockout
              , t.employee_id
              , t.auth_status_id
              , t.make_by
              , b.branch_id
              , br.branch_name
              , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
              , t.auth_1st_by
              , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
              , t.auth_2nd_by
              , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
           FROM "AspNetUsers" u
      LEFT JOIN cp_users_profile t 
             ON u."Id" = t.user_id
      LEFT JOIN cp_user_branch b 
             ON t.user_id = b.user_id
      LEFT JOIN cp_branch_info br
             ON b.branch_id = br.branch_id
          WHERE t.user_id = v_user_id;
      ELSE
        OPEN presult_set_cur FOR
           SELECT u."Id" user_id
                , t.permanent_address
                , u."UserName" user_name
                , u."FirstName" first_name
                , u."LastName" last_name
                , u."FirstName" || ' ' ||u."LastName" full_name
                , TO_CHAR(u."LockoutEnd", 'YYYY-MON-DD HH24:MI:SS') lockoutend
                , u."LockoutEnabled" Lockout
                /*, d.department_name department_name
                , g.designation_name designation_name*/
                , t.present_address
                , t.phone_number
                , t.fathers_name
                , t.mothers_name
                , t.spouse_name
                , t.emergency_contact_number
                , t.blood_group
                , t.nid
                , u."Email" email
                , t.employee_id
                , t.auth_status_id
                , t.make_by
                , b.branch_id
                , br.branch_name
                , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
                , t.auth_1st_by
                , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
                , t.auth_2nd_by
                , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
             FROM "AspNetUsers" u
        LEFT JOIN cp_users_profile t 
               ON u."Id" = t.user_id
        LEFT JOIN cp_user_branch b 
               ON t.user_id = b.user_id
        LEFT JOIN cp_branch_info br
               ON b.branch_id = br.branch_id;  
        END IF;

      EXCEPTION
        WHEN no_data_found THEN
          err.raise_error('DATA NOT FOUND');
        WHEN OTHERS THEN
          err.raise_error(SQLERRM);
    END get_users_profile_info;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE create_update_profile_info(puser_id           IN cp_users_profile.user_id%TYPE,
                                       ppermanent_address IN cp_users_profile.permanent_address%TYPE,
                                       ppresent_address   IN cp_users_profile.present_address%TYPE,
                                       pphone_number      IN cp_users_profile.phone_number%TYPE,
                                       pfathers_name      IN cp_users_profile.fathers_name%TYPE,
                                       pmothers_name      IN cp_users_profile.mothers_name%TYPE,
                                       pspouse_name       IN cp_users_profile.spouse_name%TYPE,
                                       pemergency_contact_number    IN cp_users_profile.emergency_contact_number%TYPE,
                                       pblood_group      IN cp_users_profile.blood_group%TYPE,
                                       pnid              IN cp_users_profile.nid%TYPE,
                                       pemployee_id      IN cp_users_profile.employee_id%TYPE,                                    
                                       pauth_status_id   IN cp_users_profile.auth_status_id%TYPE,
                                       pmake_by     IN cp_users_profile.make_by%TYPE,
                                       pmake_dt     IN cp_users_profile.make_dt%TYPE,
                                       pauth_1st_by IN cp_users_profile.auth_1st_by%TYPE,
                                       pauth_1st_dt IN cp_users_profile.auth_1st_dt%TYPE,
                                       pauth_2nd_by IN cp_users_profile.auth_2nd_by%TYPE,
                                       pauth_2nd_dt IN cp_users_profile.auth_2nd_dt%TYPE,
                                       presult      OUT cp_users_profile.user_id%TYPE,
                                       pstatuscode  OUT cp_users_profile.user_id%TYPE,
                                       perrmsg      OUT cp_users_profile.user_id%TYPE
                                      )
    IS
      v_user_id "AspNetUsers"."Id"%TYPE;
      v_result_count NUMBER(2):= 0;
      v_module_id NVARCHAR2(20):= null;
    BEGIN
       find_userid_by_name_id(puser_id, v_user_id, perrmsg);
       
       SELECT COUNT(t.user_id)
          INTO v_result_count
          FROM cp_users_profile t
         WHERE t.user_id = v_user_id;
         
         IF v_result_count = 0 THEN
          
           INSERT 
             INTO cp_users_profile t
                ( t.user_id
                , t.permanent_address
                , t.present_address
                , t.phone_number
                , t.fathers_name
                , t.mothers_name
                , t.spouse_name
                , t.emergency_contact_number
                , t.blood_group
                , t.nid
                , t.employee_id        
                , t.auth_status_id
                , t.make_by
                , t.make_dt
                , t.auth_1st_by
                , t.auth_1st_dt
                , t.auth_2nd_by
                , t.auth_2nd_dt
                )VALUES
                ( v_user_id
                , ppermanent_address
                , ppresent_address
                , pphone_number
                , pfathers_name
                , pmothers_name
                , pspouse_name
                , pemergency_contact_number
                , pblood_group
                , pnid
                , pemployee_id              
                , pauth_status_id
                , pmake_by
                , pmake_dt
                , pauth_1st_by
                , pauth_1st_dt
                , pauth_2nd_by
                , pauth_2nd_dt
                );  
                pstatuscode := c_action_status_add;      
         ELSE
            UPDATE cp_users_profile t 
               SET t.permanent_address = ppermanent_address
                 , t.present_address = ppresent_address
                 , t.phone_number = pphone_number
                 , t.fathers_name = pfathers_name
                 , t.mothers_name = pmothers_name
                 , t.spouse_name = pspouse_name
                 , t.emergency_contact_number = pemergency_contact_number
                 , t.nid = pnid
                 , t.employee_id = pemployee_id
                 , t.blood_group = pblood_group       
                 , t.auth_status_id = pauth_status_id
                 , t.make_by = pmake_by
                 , t.make_dt = pmake_dt
                 , t.auth_1st_by = pauth_1st_by
                 , t.auth_1st_dt = pauth_1st_dt
                 , t.auth_2nd_by = pauth_2nd_by
                 , t.auth_2nd_dt = pauth_2nd_dt
             WHERE  t.user_id = v_user_id;  
             pstatuscode := c_action_status_edt;           
         END IF; 
       presult := NVL(pemployee_id,puser_id);
       
     EXCEPTION
       WHEN NO_data_found THEN
            perrmsg := 'NO Data Found!';
  END create_update_profile_info;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE update_profile_image(pimage_queue_id    IN cp_users_profile.profile_image_queue_id%TYPE,
                                 puser_id     IN cp_users_profile.user_id%TYPE,
                                 pmake_by     IN cp_users_profile.make_by%TYPE,
                                 pmake_dt     IN cp_users_profile.make_dt%TYPE,
                                 presult      OUT cp_users_profile.user_id%TYPE,
                                 pstatuscode  OUT cp_users_profile.user_id%TYPE,
                                 perrmsg      OUT cp_users_profile.user_id%TYPE
                                )
    IS
      v_user_id "AspNetUsers"."Id"%TYPE;
      v_result_count NUMBER(2):= 0;
      v_module_id NVARCHAR2(20):= null;
    BEGIN
       find_userid_by_name_id(puser_id, v_user_id, perrmsg);
       
       SELECT COUNT(t.user_id)
          INTO v_result_count
          FROM cp_users_profile t
         WHERE t.user_id = v_user_id;
         
         IF v_result_count = 0 THEN
          
           INSERT 
             INTO cp_users_profile t
                ( t.user_id
                , t.make_by
                , t.make_dt
                , t.auth_status_id
                )VALUES
                ( v_user_id
                , pmake_by
                , SYSDATE
                , 'A'
                );  
                pstatuscode := c_action_status_add;      
         ELSE
            UPDATE cp_users_profile t 
               SET t.profile_image_queue_id = pimage_queue_id
                 , t.make_by = pmake_by
                 , t.make_dt = SYSDATE
                 , t.auth_status_id = 'A'
             WHERE  t.user_id = v_user_id;  
             pstatuscode := c_action_status_edt;           
         END IF; 
       presult := NVL(puser_id,v_user_id);
       
     EXCEPTION
       WHEN NO_data_found THEN
            perrmsg := 'NO Data Found!';
  END update_profile_image;
  --------------------------------------------------------------------------------------------------------
  /*******************************************************************************************************
  *                                                                                                      *
  *                  Uploaded Document Managmenet & Table - Insert, Update, Delte                        *
  *                                                                                                      *
  *******************************************************************************************************/
  --------------------------------------------------------------------------------------------------------
  PROCEDURE create_update_documnet_info(pmodule_id         IN cp_document_core_queue_reg.module_id%TYPE,
                                        pqueue_id          IN cp_document_core_queue_reg.queue_id%TYPE,
                                        psl_no             IN cp_document_core_queue_reg.sl_no%TYPE,
                                        premarks           IN cp_document_core_queue_reg.remarks%TYPE,
                                        pfile_navigate_url IN cp_document_core_queue_reg.file_navigate_url%TYPE,
                                        pfile_nm          IN cp_document_core_queue_reg.file_nm%TYPE,
                                        pfolder_location  IN cp_document_core_queue_reg.folder_location%TYPE,
                                        pstatus_id        IN cp_document_core_queue_reg.status_id%TYPE,
                                        pfile_guid        IN cp_document_core_queue_reg.file_guid%TYPE,
                                        pftp_flag         IN cp_document_core_queue_reg.ftp_flag%TYPE,
                                        pencrypt_flag     IN cp_document_core_queue_reg.encrypt_flag%TYPE,                                   
                                        pauth_status_id   IN cp_document_core_queue_reg.auth_status_id%TYPE,
                                        pmake_by     IN cp_document_core_queue_reg.make_by%TYPE,
                                        pmake_dt     IN cp_document_core_queue_reg.make_dt%TYPE,
                                        pauth_1st_by IN cp_document_core_queue_reg.auth_1st_by%TYPE,
                                        pauth_1st_dt IN cp_document_core_queue_reg.auth_1st_dt%TYPE,
                                        pauth_2nd_by IN cp_document_core_queue_reg.auth_2nd_by%TYPE,
                                        pauth_2nd_dt IN cp_document_core_queue_reg.auth_2nd_dt%TYPE,
                                        presult      OUT cp_document_core_queue_reg.file_guid%TYPE,
                                        pstatuscode  OUT cp_document_core_queue_reg.file_guid%TYPE,
                                        perrmsg      OUT cp_document_core_queue_reg.file_guid%TYPE
                                      )
    IS
      v_user_id "AspNetUsers"."Id"%TYPE;
      v_result_count NUMBER(2):= 0;
      v_module_id NVARCHAR2(20):= null;
    BEGIN

       SELECT COUNT(t.queue_id)
          INTO v_result_count
          FROM cp_document_core_queue_reg t
         WHERE t.queue_id = pqueue_id
           AND t.sl_no = psl_no;
         
         IF v_result_count = 0 THEN
          
           INSERT 
             INTO cp_document_core_queue_reg t
                ( t.module_id
                , t.queue_id
                , t.sl_no
                , t.remarks
                , t.file_navigate_url
                , t.file_nm
                , t.folder_location
                , t.status_id
                , t.file_guid 
                , t.ftp_flag
                , t.encrypt_flag      
                , t.auth_status_id
                , t.make_by
                , t.make_dt
                , t.auth_1st_by
                , t.auth_1st_dt
                , t.auth_2nd_by
                , t.auth_2nd_dt
                )VALUES
                ( pmodule_id
                , pqueue_id
                , psl_no
                , premarks
                , pfile_navigate_url
                , pfile_nm
                , pfolder_location
                , pstatus_id
                , pfile_guid 
                , pftp_flag 
                , pencrypt_flag        
                , pauth_status_id
                , pmake_by
                , SYSDATE
                , pauth_1st_by
                , pauth_1st_dt
                , pauth_2nd_by
                , pauth_2nd_dt
                );  
                pstatuscode := c_action_status_add;      
         ELSE
            UPDATE cp_document_core_queue_reg t 
               SET t.module_id = pmodule_id
                 , t.queue_id = pqueue_id
                 , t.sl_no = psl_no
                 , t.remarks = premarks
                 , t.file_navigate_url = pfile_navigate_url
                 , t.file_nm = pfile_nm
                 , t.folder_location = pfolder_location
                 , t.status_id = pstatus_id
                 , t.file_guid = pfile_guid  
                 , t.ftp_flag = pftp_flag
                 , t.encrypt_flag = pencrypt_flag
                 , t.auth_status_id = pauth_status_id
                 , t.auth_1st_by = pauth_1st_by
                 , t.auth_1st_dt = pauth_1st_dt
                 , t.auth_2nd_by = pauth_2nd_by
                 , t.auth_2nd_dt = pauth_2nd_dt
             WHERE  t.queue_id = pqueue_id;  
             pstatuscode := c_action_status_edt;           
         END IF; 
       presult := pqueue_id;
       
     EXCEPTION
       WHEN NO_data_found THEN
            perrmsg := 'NO Data Found!';
  END create_update_documnet_info;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_document_last_queue_id(presult    OUT cp_document_core_queue_reg.queue_id%TYPE
                                       ) IS
      v_result cp_document_core_queue_reg.queue_id%TYPE;
      BEGIN      
        SELECT LPAD((NVL(MAX(t.queue_id),0) + 1),9, 0)
          INTO presult
          FROM cp_document_core_queue_reg t;
   END get_document_last_queue_id;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_document_list_by_queue_id(pqueue_id  IN cp_document_core_queue_reg.queue_id%TYPE,
                                          psl_no     IN cp_document_core_queue_reg.sl_no%TYPE,
                                          puser_id   IN cp_users_profile.user_id%TYPE,
                                          presult_set_cur OUT SYS_REFCURSOR
                                          ) IS
      v_result cp_document_core_queue_reg.queue_id%TYPE;
      v_user_id "AspNetUsers"."Id"%TYPE;
      errMsg nvarchar2(1000);
      BEGIN 
        find_userid_by_name_id(puser_id, v_user_id, errMsg);
        IF pqueue_id IS NOT NULL THEN     
          OPEN presult_set_cur FOR
           SELECT t.module_id
                , t.queue_id
                , t.sl_no
                , t.remarks
                , t.file_navigate_url
                , t.file_nm
                , t.folder_location
                , t.status_id
                , t.file_guid
                , t.ftp_flag
                , t.encrypt_flag
                , t.auth_status_id
                , t.make_by
                , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
                , t.auth_1st_by
                , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
                , t.auth_2nd_by
                , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
             FROM cp_document_core_queue_reg t
            WHERE t.queue_id = pqueue_id
              AND t.sl_no = NVL(psl_no, t.sl_no);
       ELSE 
         OPEN presult_set_cur FOR
           SELECT t.module_id
                , t.queue_id
                , t.sl_no
                , t.remarks
                , t.file_navigate_url
                , t.file_nm
                , t.folder_location
                , t.status_id
                , t.file_guid
                , t.ftp_flag
                , t.encrypt_flag
                , t.auth_status_id
                , t.make_by
                , TO_CHAR(t.make_dt,'DD/MM/YYYY') make_dt
                , t.auth_1st_by
                , TO_CHAR(t.auth_1st_dt,'DD/MM/YYYY') auth_1st_dt
                , t.auth_2nd_by
                , TO_CHAR(t.auth_2nd_dt,'DD/MM/YYYY') auth_2nd_dt             
             FROM cp_document_core_queue_reg t,
                  cp_users_profile p 
            WHERE t.queue_id = p.profile_image_queue_id
              AND p.user_id = v_user_id;
      END IF; 
   END get_document_list_by_queue_id;
  --------------------------------------------------------------------------------------------------------    
  PROCEDURE create_logged_user_token(puser_name        IN cp_logged_user_token.user_name%TYPE,
                                     pbrowser_details  IN cp_logged_user_token.browser_details%TYPE,
                                     plocal_ip         IN cp_logged_user_token.local_ip %TYPE,
                                     pjwt_token        IN cp_logged_user_token.jwt_token %TYPE,
                                     ptoken_request_no IN cp_logged_user_token.token_request_no%TYPE,
                                     presult      OUT cp_document_core_queue_reg.file_guid%TYPE,
                                     pstatuscode  OUT cp_document_core_queue_reg.file_guid%TYPE,
                                     perrmsg      OUT cp_document_core_queue_reg.file_guid%TYPE) IS

    v_user_id cp_user_module.user_id%TYPE;
    v_result_count NUMBER(2):= 0;
    BEGIN 
      
      SELECT count(t.local_ip)
        INTO v_result_count
        FROM cp_logged_user_token t
       WHERE t.local_ip = t.local_ip
         AND t.browser_details = pbrowser_details 
         AND t.user_name = puser_name;
               
      IF plocal_ip IS NOT NULL AND pbrowser_details IS NOT NULL THEN
          IF v_result_count = 0 THEN
            INSERT 
               INTO cp_logged_user_token t
                  ( t.user_name
                  , t.local_ip
                  , t.browser_details
                  , t.jwt_token
                  , t.token_request_no
                  )VALUES
                  ( puser_name
                  , plocal_ip
                  , pbrowser_details
                  , pjwt_token
                  , ptoken_request_no
                  );
           ELSE 
             UPDATE cp_logged_user_token t
                SET t.jwt_token = pjwt_token
              WHERE t.local_ip = t.local_ip
                AND t.browser_details = pbrowser_details 
                AND t.user_name = puser_name;
           END IF;
       END IF;

    EXCEPTION
      WHEN no_data_found THEN
        err.raise_error('DATA NOT FOUND');
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
  END create_logged_user_token;  
 --------------------------------------------------------------------------------------------------------    
  PROCEDURE get_logged_user_token(puser_name        IN cp_logged_user_token.user_name%TYPE,
                                  pbrowser_details  IN cp_logged_user_token.browser_details%TYPE,
                                  plocal_ip         IN cp_logged_user_token.local_ip%TYPE,
                                  pjwt_token        IN cp_logged_user_token.jwt_token%TYPE,
                                  ptoken_request_no IN cp_logged_user_token.token_request_no%TYPE,
                                  presult_set_cur OUT SYS_REFCURSOR) IS
    v_result_count NUMBER(2):= 0;
    BEGIN       
      IF plocal_ip IS NOT NULL OR pbrowser_details IS NOT NULL THEN
        OPEN presult_set_cur FOR
          SELECT t.user_name,
                 t.browser_details,
                 t.local_ip,
                 t.jwt_token,
                 t.token_request_no,
                 t.last_request_time               
            FROM cp_logged_user_token t
           WHERE t.local_ip = plocal_ip
             AND t.browser_details = pbrowser_details;
       END IF;

    EXCEPTION
      WHEN no_data_found THEN
        err.raise_error('DATA NOT FOUND');
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
  END get_logged_user_token;
  --------------------------------------------------------------------------------------------------------    
  PROCEDURE delete_logged_user_token(puser_name        IN cp_logged_user_token.user_name%TYPE,
                                     pbrowser_details  IN cp_logged_user_token.browser_details%TYPE,
                                     plocal_ip         IN cp_logged_user_token.local_ip %TYPE,
                                     pjwt_token        IN cp_logged_user_token.jwt_token %TYPE,
                                     ptoken_request_no IN cp_logged_user_token.token_request_no%TYPE,
                                     presult      OUT cp_document_core_queue_reg.file_guid%TYPE,
                                     pstatuscode  OUT cp_document_core_queue_reg.file_guid%TYPE,
                                     perrmsg      OUT cp_document_core_queue_reg.file_guid%TYPE) IS

    v_user_id cp_user_module.user_id%TYPE;
    v_result_count NUMBER(2):= 0;
    BEGIN 
      
      SELECT count(t.local_ip)
        INTO v_result_count
        FROM cp_logged_user_token t
       WHERE t.local_ip = NVL(plocal_ip,t.local_ip)
         AND t.browser_details = nvl(pbrowser_details,t.browser_details) 
         AND t.user_name = nvl(puser_name,t.user_name);

      IF v_result_count > 0 THEN
        IF plocal_ip IS NOT NULL THEN
           DELETE                  
              FROM cp_logged_user_token t
             WHERE t.local_ip = plocal_ip;
         ELSIF pbrowser_details IS NOT NULL THEN
           DELETE                  
              FROM cp_logged_user_token t
             WHERE t.browser_details = pbrowser_details;
         ELSE
           DELETE                  
              FROM cp_logged_user_token t
             WHERE t.browser_details = pbrowser_details
               AND t.local_ip = plocal_ip;
         END IF;
       END IF;

    EXCEPTION
      WHEN no_data_found THEN
        err.raise_error('DATA NOT FOUND');
      WHEN OTHERS THEN
        err.raise_error(SQLERRM);
  END delete_logged_user_token;  
  --------------------------------------------------------------------------------------------------------
  /*******************************************************************************************************
  *                                                                                                      *
  *                     Authorization Log creation, Updating & inserting                                 *
  *                                                                                                      *
  *******************************************************************************************************/
  --------------------------------------------------------------------------------------------------------
  PROCEDURE create_authorization_log(pmodule_id        IN cp_authorization_log.module_id%TYPE,
                                     pqueue_id         IN cp_authorization_log.queue_id%TYPE,
                                     pmenu_id          IN cp_authorization_log.menu_id%TYPE,
                                     ptable_name       IN cp_authorization_log.table_name%TYPE,
                                     ptable_rowid      IN cp_authorization_log.table_rowid%TYPE,
                                     pcolumn_name      IN cp_authorization_log.column_name%TYPE,
                                     pdata_type        IN cp_authorization_log.data_type%TYPE,
                                     pold_value        IN cp_authorization_log.old_value%TYPE,
                                     pnew_value        IN cp_authorization_log.new_value%TYPE,
                                     paction_status    IN cp_authorization_log.action_status%TYPE,
                                     premarks          IN cp_authorization_log.remarks%TYPE,                                   
                                     pprimary_table_flag   IN cp_authorization_log.primary_table_flag%TYPE,
                                     plog_status       IN cp_authorization_log.log_status%TYPE,
                                     preason_decline   IN cp_authorization_log.reason_decline%TYPE,
                                     pmake_by     IN cp_authorization_log.make_by%TYPE,
                                     pmake_dt     IN cp_authorization_log.make_dt%TYPE,
                                     pauth_1st_by IN cp_authorization_log.auth_1st_by%TYPE,
                                     pauth_1st_dt IN cp_authorization_log.auth_1st_dt%TYPE,
                                     pauth_2nd_by IN cp_authorization_log.auth_2nd_by%TYPE,
                                     pauth_2nd_dt IN cp_authorization_log.auth_2nd_dt%TYPE,
                                     perrmsg      OUT cp_authorization_log.queue_id%TYPE,
                                     pstatuscode  OUT cp_authorization_log.queue_id%TYPE,
                                     presult      OUT cp_authorization_log.queue_id%TYPE
                                   )
    IS
        v_result_count NUMBER(2):= 0;    
    BEGIN 
        SELECT count(*)
            INTO v_result_count
            FROM cp_authorization_log t
           WHERE t.table_rowid = ptable_rowid
             AND t.log_status != c_auth_status_unauthorized;

          IF v_result_count != 0 THEN
            err.raise_error('Unauthorized Data Found for this rowid!!!');
          END IF;
                   
           INSERT 
             INTO cp_authorization_log t
                ( t.module_id
                , t.queue_id
                , t.menu_id
                , t.table_name
                , t.table_rowid
                , t.column_name
                , t.data_type
                , t.old_value 
                , t.new_value
                , t.action_status 
                , t.remarks
                , t.primary_table_flag      
                , t.log_status
                , t.reason_decline
                , t.make_by
                , t.make_dt
                , t.auth_1st_by
                , t.auth_1st_dt
                , t.auth_2nd_by
                , t.auth_2nd_dt
                )VALUES
                ( pmodule_id
                , pqueue_id
                , pmenu_id
                , ptable_name
                , ptable_rowid
                , pcolumn_name
                , pdata_type
                , pold_value 
                , pnew_value
                , paction_status 
                , premarks
                , pprimary_table_flag      
                , plog_status
                , preason_decline
                , pmake_by
                , sysdate
                , pauth_1st_by
                , pauth_1st_dt
                , pauth_2nd_by
                , pauth_2nd_dt
                );         
     EXCEPTION
       WHEN NO_data_found THEN
            perrmsg := 'NO Data Found!';
  END create_authorization_log;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_rowid_by_table_name_column(p_table_name  IN NVARCHAR2,
                                           p_column_name IN NVARCHAR2,
                                           p_value       IN NVARCHAR2,
                                           presult       OUT ROWID,
                                           pstatuscode   OUT NVARCHAR2,
                                           perrmsg       NVARCHAR2
                                           ) IS
       v_sql VARCHAR2(4000);
      BEGIN 
           v_sql := 'SELECT ROWID FROM ' || p_table_name || ' WHERE ' || p_column_name || ' = :1';
           EXECUTE IMMEDIATE v_sql INTO presult USING p_value;
   END get_rowid_by_table_name_column;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_table_data_by_table_name_column(p_table_name  IN NVARCHAR2,
                                                p_column_name IN NVARCHAR2,
                                                p_value       IN NVARCHAR2,
                                                presult_set_cur OUT SYS_REFCURSOR) IS
       v_sql VARCHAR2(4000);
      BEGIN 
           v_sql := 'SELECT * FROM ' || p_table_name || ' WHERE ' || p_column_name || ' = :1';
           OPEN presult_set_cur FOR v_sql USING p_value;
   END get_table_data_by_table_name_column;
  --------------------------------------------------------------------------------------------------------
  FUNCTION user_access_in_application(puser_id        IN "AspNetUsers"."Id"%TYPE,
                                      pmodule_id      IN cp_module_info.module_id%TYPE)                             
    RETURN user_access_tab
    PIPELINED IS

    CURSOR c_CBS_ROLE IS
       SELECT p.menu_id
            , p.menu_title
            , p.parent_menu_id
            , p.parent_menu_name
         FROM
           (SELECT t.menu_id
                 , t.menu_title
                 , t.parent_menu_id
                 , c.menu_title parent_menu_name
             FROM cp_user_module g,
                  cp_role_grant_menu m
            INNER JOIN cp_menu_master t
               ON (m.menu_id = t.menu_id)
              LEFT JOIN cp_menu_master c
               ON t.parent_menu_id = c.menu_id,
               cp_module_info k
            WHERE g.user_id = puser_id
              AND t.module_id = pmodule_id
              AND g.module_id = pmodule_id
              AND m.role_id = g.role_id
              AND k.module_id = g.module_id
         UNION ALL  
            SELECT t.menu_id
                  , t.menu_title
                  , t.parent_menu_id
                  , c.menu_title parent_menu_name
               FROM cp_user_grant_menu g
              INNER JOIN cp_menu_master t
                 ON (g.menu_id = t.menu_id)
               LEFT JOIN cp_menu_master c
                 ON t.parent_menu_id = c.menu_id,
                    cp_module_info m
              WHERE g.user_id = puser_id
                AND t.module_id = pmodule_id
                AND m.module_id = pmodule_id
                ORDER BY menu_id) p,
                cp_authorization_log a
                where p.menu_id = a.menu_id
                  AND a.log_status='U';
    TYPE c_CBS_ROLE_type IS TABLE OF c_CBS_ROLE%ROWTYPE;
    rec_CBS_ROLE c_CBS_ROLE_type;

    v_menu_access user_access_type := NULL;

  BEGIN
    -- Get details records of function privileges

    OPEN c_CBS_ROLE;
    LOOP
      FETCH c_CBS_ROLE BULK COLLECT
        INTO rec_CBS_ROLE;
      FOR i IN 1 .. rec_CBS_ROLE.count LOOP

        v_menu_access.user_id           := null;
        v_menu_access.menu_id           := rec_CBS_ROLE(i).menu_id;
        v_menu_access.menu_title        := rec_CBS_ROLE(i).menu_title;
        v_menu_access.parent_menu_id    := rec_CBS_ROLE(i).parent_menu_id;
        v_menu_access.parent_menu_name  := rec_CBS_ROLE(i).parent_menu_name;
        PIPE ROW(v_menu_access);
      END LOOP;
      EXIT WHEN c_CBS_ROLE%NOTFOUND;
    END LOOP;

    CLOSE c_CBS_ROLE;

  END user_access_in_application;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE user_access_in_application(puser_id             IN "AspNetUsers"."Id"%TYPE,
                                       pmodule_id           IN cp_module_info.module_id%TYPE,
                                       presult_set_cur OUT SYS_REFCURSOR) IS
    v_user_id "AspNetUsers"."Id"%TYPE;
    errMsg nvarchar2(1000);

  BEGIN
    find_userid_by_name_id(puser_id, v_user_id, errMsg);
    OPEN presult_set_cur FOR
      SELECT t.menu_id, t.menu_title
        FROM TABLE(cp_admin.user_access_in_application(v_user_id,
                                              pmodule_id)) t
             group by t.menu_id, t.menu_title;

  END user_access_in_application;
  -------------------------------------------------------------------------------------------------------- 
  PROCEDURE get_unauthorized_data_list(pmenu_id             IN cp_menu_master.menu_id%TYPE,
                                       pmodule_id           IN cp_module_info.module_id%TYPE,
                                       presult_set_cur OUT SYS_REFCURSOR) IS
  BEGIN
    OPEN presult_set_cur FOR
        SELECT t.module_id,
               t.menu_id,
               t.queue_id, 
               t.action_status,
               t.remarks,
               t.make_by,
               t.make_dt
          FROM cp_authorization_log t
         WHERE t.module_id = pmodule_id
           AND t.menu_id =  pmenu_id
           AND t.primary_table_flag = 1
         GROUP BY t.menu_id, 
                  t.module_id,
                  t.queue_id,
                  t.action_status,
                  t.remarks,
                  t.make_by,
                  t.make_dt;

  END get_unauthorized_data_list;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE get_unauthorize_data_by_queue_id(p_queue_id             IN cp_authorization_log.queue_id%TYPE,
                                             presult_set_cur OUT SYS_REFCURSOR) IS
  BEGIN
    OPEN presult_set_cur FOR
         SELECT t.module_id,    
                t.queue_id,  
                t.menu_id, 
                t.table_name,    
                t.table_rowid,  
                t.column_name,
                t.data_type, 
                t.old_value,   
                t.new_value,  
                t.action_status,   
                t.remarks,   
                t.make_by,  
                t.make_dt,
                t.auth_1st_by,
                t.auth_2nd_by,
                t.auth_1st_dt,
                t.auth_2nd_dt,
                t.primary_table_flag,
                t.log_status,
                t.reason_decline
          FROM cp_authorization_log t
         WHERE t.queue_id = p_queue_id;

  END get_unauthorize_data_by_queue_id;
  --------------------------------------------------------------------------------------------------------  
  PROCEDURE authorization_decline_by_queue_id(pqueue_id              IN cp_authorization_log.queue_id%TYPE,
                                              puser_id               IN cp_authorization_log.make_by%TYPE, 
                                              plog_status            IN cp_authorization_log.log_status%TYPE,
                                              pdecline_reason        IN cp_authorization_log.reason_decline%TYPE,                                       
                                              presult      OUT cp_menu_master.menu_id%TYPE,
                                              pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                                              perrmsg      OUT cp_menu_master.menu_title%TYPE)
      IS
        v_result_count NUMBER(2):= 0;
        v_result_hist cp_authorization_log%ROWTYPE;
        v_rowid_mst    VARCHAR2(500);
        v_db_name      VARCHAR2(40);
        v_rowid_log    VARCHAR2(500);
        v_string_value VARCHAR2(1100);
        v_make_by   VARCHAR2(15);
        v_primary_tbl_flag_pa NUMBER(1);
        v_make_dt   DATE;
        v_delete_sp VARCHAR2(300);
        v_rowid_pa            VARCHAR2(500);
        v_action_status       VARCHAR2(3);
        v_post_auth_sp        VARCHAR2(300);
        v_bef_auth_sp         VARCHAR2(300);
        v_table_name_pa       VARCHAR2(30);
        v_oldval cp_authorization_log.Old_Value%type;
        v_newval cp_authorization_log.New_Value%type;
        v_lst_action cp_authorization_log.action_status%type;
        v_oldval_numb NUMERIC(21, 6);
        v_oldval_int  INT;
        v_oldval_date DATE;
        v_newval_numb NUMERIC(21, 6); 
        v_newval_date DATE;
        v_newval_int  INT;
        v_oldval_char cp_authorization_log.Old_Value%type;
        v_newval_char cp_authorization_log.Old_Value%type;
        CURSOR core_auth_table IS
          SELECT module_id, 
                 queue_id,
                 menu_id,
                 table_name,
                 table_rowid,
                 column_name,
                 data_type,
                 old_value,
                 new_value,
                 action_status ,  
                 remarks,
                 make_by,
                 make_dt,
                 auth_1st_by,
                 auth_2nd_by,
                 auth_1st_dt,
                 auth_2nd_dt,
                 primary_table_flag,
                 log_status,
                 reason_decline,
                 ROWID
            FROM cp_authorization_log;

        TYPE cursor_type IS REF CURSOR RETURN core_auth_table%ROWTYPE;
        unauthorize_cur  cursor_type;
        unauthorize_data core_auth_table%ROWTYPE;
        pUserid2 VARCHAR2(50) := null;
      BEGIN
        SELECT COUNT(*)
          INTO v_result_count
          FROM cp_authorization_log t
         WHERE t.queue_id = pqueue_id
           AND t.log_status != c_auth_status_unauthorized;

        IF v_result_count != 0 THEN
          err.raise_error('This request already complete!!!');
        END IF;
        
        --IF v_result_count > 0 THEN 
          OPEN unauthorize_cur FOR
            SELECT t.module_id,    
                   t.queue_id,  
                   t.menu_id, 
                   t.table_name,    
                   t.table_rowid,  
                   t.column_name,
                   t.data_type, 
                   t.old_value,   
                   t.new_value,  
                   t.action_status,   
                   t.remarks,   
                   t.make_by,  
                   t.make_dt,
                   t.auth_1st_by,
                   t.auth_2nd_by,
                   t.auth_1st_dt,
                   t.auth_2nd_dt,
                   t.primary_table_flag,
                   t.log_status,
                   t.reason_decline,
                   ROWID
             FROM cp_authorization_log t
            WHERE t.queue_id = pqueue_id
              AND t.log_status = c_auth_status_unauthorized;  
        -- END IF;
         
         LOOP
            FETCH unauthorize_cur
              INTO unauthorize_data;
            EXIT WHEN unauthorize_cur%NOTFOUND;
            
            v_rowid_mst := unauthorize_data.table_rowid; -- Target table rowid 
            v_rowid_log := unauthorize_data.rowid;       -- Authorization table log id
            v_make_by := unauthorize_data.make_by;       -- Assigining make by user
            v_make_dt := unauthorize_data.make_dt;       -- Assigining Make data 
            
            IF unauthorize_data.primary_table_flag = 1 THEN
              v_rowid_pa            := v_rowid_mst;
              v_primary_tbl_flag_pa := unauthorize_data.primary_table_flag;
              v_action_status       := unauthorize_data.action_status;
              v_table_name_pa       := unauthorize_data.table_name;
            END IF;
            
            IF plog_status = 'A' THEN
              BEGIN
                IF plog_status = 'A' AND v_primary_tbl_flag_pa = 1 THEN
                    v_bef_auth_sp := get_object_before_auth(v_table_name_pa,cp_post_auth_procedure,v_db_name);
                      IF v_bef_auth_sp IS NOT NULL THEN
                        v_bef_auth_sp := 'Begin ' || v_db_name || '.' || v_bef_auth_sp ||
                                         '(:log_status,:ActionStatus,:Maker,:MakeDate,:Authorizer,:AuthorizeDate,:Rowid,:statuscode,:perrmsg); End;';
                        EXECUTE IMMEDIATE (v_bef_auth_sp)
                          USING c_auth_status_authorized, v_action_status, v_make_by, v_make_dt, puser_id, SYSDATE, v_rowid_pa, OUT pstatuscode, OUT perrmsg;
                          IF perrmsg IS NOT NULL THEN
                            err.raise_error(perrmsg);
                          END IF;
                          create_authorization_log_history(v_rowid_log,puser_id,pUserid2,plog_status,pdecline_reason,presult,pstatuscode,perrmsg);
                          pstatuscode := c_action_status_add;
                     END IF;
                  END IF;
               END;
               IF unauthorize_data.action_status = 'ADD' THEN
                   v_string_value := 'update ' || unauthorize_data.table_name || '
                           set AUTH_STATUS_ID =:c_auth_status_authorized,
                           MAKE_BY =:v_make_by,
                           MAKE_DT =:v_make_dt,
                           AUTH_1ST_BY=:pUser_id,
                           AUTH_2ND_BY=:pUserid2,
                           AUTH_1ST_DT=sysdate,
                           AUTH_2ND_DT=sysdate
                           where ROWID =:v_rowid_mst and AUTH_STATUS_ID=:c_auth_status_unauthorized';
                        EXECUTE IMMEDIATE v_string_value
                          USING c_auth_status_authorized, v_make_by, v_make_dt, puser_id, puser_id, v_rowid_mst, c_auth_status_unauthorized;
                         dbms_output.put_line(v_rowid_log); 
                         create_authorization_log_history(v_rowid_log,puser_id,pUserid2,plog_status,pdecline_reason,presult,pstatuscode,perrmsg);
                         pstatuscode := c_action_status_add;
                      ELSIF unauthorize_data.action_status = 'DEL' THEN

                        v_delete_sp := get_object_before_auth(v_table_name_pa,cp_delete_auth_procedure,v_db_name);

                        IF v_delete_sp IS NULL THEN
                          v_string_value := 'update ' || unauthorize_data.table_name ||
                                            ' set AUTH_STATUS_ID =:c_auth_status_declined,
                               MAKE_BY =:v_make_by,
                               MAKE_DT =:v_make_dt,
                               AUTH_1ST_BY=:pUser_id,
                               AUTH_2ND_BY=:pUserid2,
                               AUTH_1ST_DT=sysdate,
                               AUTH_2ND_DT=sysdate  where ROWID =:v_rowid_mst';
                          EXECUTE IMMEDIATE v_string_value
                            USING c_auth_status_declined, v_make_by, v_make_dt, puser_id, puser_id, v_rowid_mst;   
                            create_authorization_log_history(v_rowid_log,puser_id,pUserid2,plog_status,pdecline_reason,presult,pstatuscode,perrmsg);                       
                            pstatuscode := c_action_status_add;
                        ELSE
                          v_delete_sp := 'Begin ' || v_db_name || '.' || v_delete_sp ||
                                         '(:ActionStatus,:Maker,:MakeDate,:Authorizer,:AuthorizeDate,:Rowid,:ErrorCode,:ErrDesc); End;';

                          EXECUTE IMMEDIATE (v_delete_sp)
                            USING v_action_status, v_make_by, v_make_dt, puser_id, SYSDATE, v_rowid_pa, OUT pstatuscode, OUT perrmsg;
                            create_authorization_log_history(v_rowid_log,puser_id,pUserid2,plog_status,pdecline_reason,presult,pstatuscode,perrmsg);                       
                            pstatuscode := c_action_status_add;
                        END IF;
                      ELSIF unauthorize_data.action_status = 'EDT' THEN
                        v_oldval     := unauthorize_data.old_value;
                        v_newval     := unauthorize_data.new_value;
                        v_lst_action := unauthorize_data.action_status;

                        IF unauthorize_data.data_type = 'CHAR' THEN
                          v_oldval_char := v_oldval;
                          v_newval_char := v_newval;
                          IF unauthorize_data.column_name = 'MAKE_BY' THEN

                            v_string_value := 'update ' || unauthorize_data.table_name ||
                                              ' set ' || unauthorize_data.column_name ||
                                              ' =:v_Newval_CHAR,
                            MAKE_DT =:v_make_dt,
                            AUTH_1ST_BY=:pUser_id,
                            AUTH_2ND_BY=:pUserid2,
                            AUTH_1ST_DT=sysdate,
                            AUTH_2ND_DT=sysdate
                            where ROWID =:v_rowid_mst';
                            EXECUTE IMMEDIATE v_string_value
                              USING v_newval_char, c_auth_status_authorized, v_make_dt, puser_id, puserid2, v_rowid_mst;
                              create_authorization_log_history(v_rowid_log,puser_id,pUserid2,plog_status,pdecline_reason,presult,pstatuscode,perrmsg);
                              pstatuscode := c_action_status_add;
                          ELSE
                            v_string_value := 'update ' || unauthorize_data.table_name ||
                                              ' set ' || unauthorize_data.column_name ||
                                              ' =:v_Newval_CHAR,
                            MAKE_BY =:v_make_by,
                            MAKE_DT =:v_make_dt,
                            AUTH_1ST_BY=:pUser_id,
                            AUTH_2ND_BY=:pUserid2,
                            AUTH_1ST_DT=sysdate,
                            AUTH_2ND_DT=sysdate
                            where ROWID =:v_rowid_mst';
                            EXECUTE IMMEDIATE v_string_value
                              USING v_newval_char, c_auth_status_authorized, v_make_by, v_make_dt, puser_id, puserid2, v_rowid_mst;
                              create_authorization_log_history(v_rowid_log,puser_id,pUserid2,plog_status,pdecline_reason,presult,pstatuscode,perrmsg);
                              pstatuscode := c_action_status_add;
                          END IF;
                        ELSIF UPPER(unauthorize_data.data_type) = 'STRING' THEN
                          v_oldval_char := v_oldval;
                          v_newval_char := v_newval;

                          v_string_value := 'update ' || unauthorize_data.table_name ||
                                            ' set ' || unauthorize_data.column_name ||
                                            ' =:v_newval_char,
                              MAKE_BY =:v_make_by,
                              MAKE_DT =:v_make_dt,
                              AUTH_1ST_BY=:pUser_id,
                              AUTH_2ND_BY=:pUserid2,
                              AUTH_1ST_DT=sysdate,
                              AUTH_2ND_DT=sysdate
                              where ROWID =:v_rowid_mst';
                          EXECUTE IMMEDIATE v_string_value
                            USING v_newval_char, v_make_by, v_make_dt, puser_id, puserid2, v_rowid_mst;   
                            create_authorization_log_history(v_rowid_log,puser_id,pUserid2,plog_status,pdecline_reason,presult,pstatuscode,perrmsg);                     
                            pstatuscode := c_action_status_add;
                        ELSIF unauthorize_data.data_type = 'NUMB' THEN
                          v_oldval_numb := to_number(v_oldval);
                          v_newval_numb := to_number(v_newval);

                          v_string_value := 'update ' || unauthorize_data.table_name ||
                                            ' set ' || unauthorize_data.column_name ||
                                            ' =:v_Newval_NUMB,
                              MAKE_BY =:v_make_by,
                              MAKE_DT =:v_make_dt,
                              AUTH_1ST_BY=:pUser_id,
                              AUTH_2ND_BY=:pUserid2,
                              AUTH_1ST_DT=sysdate,
                              AUTH_2ND_DT=sysdate
                              where ROWID =:v_rowid_mst';
                          EXECUTE IMMEDIATE v_string_value
                            USING v_newval_numb, v_make_by, v_make_dt, puser_id, puserid2, v_rowid_mst;                  
                            create_authorization_log_history(v_rowid_log,puser_id,pUserid2,plog_status,pdecline_reason,presult,pstatuscode,perrmsg);
                            pstatuscode := c_action_status_add;
                        ELSIF unauthorize_data.data_type = 'INT' THEN
                          v_oldval_int := to_number(v_oldval);
                          v_newval_int := to_number(v_newval);

                          v_string_value := 'update ' || unauthorize_data.table_name ||
                                            ' set ' || unauthorize_data.column_name ||
                                            ' =:v_Newval_INT,
                              MAKE_BY =:v_make_by,
                              MAKE_DT =:v_make_dt,
                              AUTH_1ST_BY=:pUser_id,
                              AUTH_2ND_BY=:pUserid2,
                              AUTH_1ST_DT=sysdate,
                              AUTH_2ND_DT=sysdate
                              where ROWID =:v_rowid_mst';
                          EXECUTE IMMEDIATE v_string_value
                            USING v_newval_int, v_make_by, v_make_dt, puser_id, puserid2, v_rowid_mst;                   
                            create_authorization_log_history(v_rowid_log,puser_id,pUserid2,plog_status,pdecline_reason,presult,pstatuscode,perrmsg);
                            pstatuscode := c_action_status_add;
                        ELSIF unauthorize_data.data_type = 'DATE' THEN
                          v_oldval_date := to_date(v_oldval, 'DD-MM-RRRR');
                          v_newval_date := to_date(v_newval, 'DD-MM-RRRR');

                          v_string_value := 'update ' || unauthorize_data.table_name ||
                                            ' set ' || unauthorize_data.column_name ||
                                            ' =:v_Newval_DATE,
                               MAKE_BY =:v_make_by,
                               MAKE_DT =:v_make_dt,
                               AUTH_1ST_BY=:pUser_id,
                               AUTH_2ND_BY=:pUserid2,
                               AUTH_1ST_DT=sysdate,
                               AUTH_2ND_DT=sysdate
                               where ROWID =:v_rowid_mst';
                          EXECUTE IMMEDIATE v_string_value
                            USING v_newval_date, v_make_by, v_make_dt, puser_id, puserid2, v_rowid_mst;               
                            create_authorization_log_history(v_rowid_log,puser_id,pUserid2,plog_status,pdecline_reason,presult,pstatuscode,perrmsg);
                            pstatuscode := c_action_status_add;
                        END IF;
                        dbms_output.put_line(unauthorize_data.table_name);
                        v_string_value := 'update ' || unauthorize_data.table_name || '
                               set AUTH_STATUS_ID =:c_auth_status_authorized,
                               AUTH_1ST_BY=''' || puser_id || ''',
                               AUTH_1ST_DT =sysdate
                               where ROWID =:v_rowid_mst and AUTH_STATUS_ID=:c_auth_status_unauthorized';
                        EXECUTE IMMEDIATE v_string_value
                          USING c_auth_status_authorized, v_rowid_mst, c_auth_status_unauthorized;
                          pstatuscode := c_action_status_add;
                      END IF; 
            ELSIF plog_status = 'D' THEN
              IF unauthorize_data.action_status = 'ADD' THEN
                  v_bef_auth_sp := get_object_before_auth(v_table_name_pa,cp_delete_auth_procedure,v_db_name);
                  IF v_delete_sp IS NULL THEN
                      v_string_value := 'Delete from ' || unauthorize_data.table_name ||
                                        ' where ROWID =:v_rowid_mst and AUTH_STATUS_ID =:v_UnAuth_data';
                      EXECUTE IMMEDIATE v_string_value
                        USING v_rowid_mst, c_auth_status_unauthorized;
                        create_authorization_log_history(v_rowid_log,puser_id,pUserid2,plog_status,pdecline_reason,presult,pstatuscode,perrmsg);
                        pstatuscode := c_action_status_del;
                  ELSE
                      v_delete_sp := 'Begin ' || v_db_name || '.' || v_bef_auth_sp ||
                                     '(:log_status,:ActionStatus,:Maker,:MakeDate,:Authorizer,:AuthorizeDate,:Rowid,:statuscode,:perrmsg); End;';

                      EXECUTE IMMEDIATE (v_delete_sp)
                        USING c_auth_status_authorized, v_action_status, v_make_by, v_make_dt, puser_id, SYSDATE, v_rowid_pa, OUT pstatuscode, OUT perrmsg;
                        create_authorization_log_history(v_rowid_log,puser_id,pUserid2,plog_status,pdecline_reason,presult,pstatuscode,perrmsg);
                        pstatuscode := c_action_status_del;
                  END IF;
                ELSIF unauthorize_data.action_status = 'EDT' THEN
                       v_string_value := 'update ' || unauthorize_data.table_name || '
                       set AUTH_STATUS_ID =:c_auth_status_authorized
                       where ROWID =:v_rowid_mst and AUTH_STATUS_ID=:c_auth_status_unauthorized';
                    EXECUTE IMMEDIATE v_string_value
                      USING c_auth_status_authorized, v_rowid_mst, c_auth_status_unauthorized;
                      create_authorization_log_history(v_rowid_log,puser_id,pUserid2,plog_status,pdecline_reason,presult,pstatuscode,perrmsg);
                      pstatuscode := c_action_status_del;
                  ELSIF unauthorize_data.action_status = 'DEL' THEN
                       v_string_value := 'update ' || unauthorize_data.table_name || '
                       set AUTH_STATUS_ID =:c_auth_status_authorized
                       where ROWID =:v_rowid_mst and AUTH_STATUS_ID=:c_auth_status_unauthorized';
                    EXECUTE IMMEDIATE v_string_value
                      USING c_auth_status_authorized, v_rowid_mst, c_auth_status_unauthorized;
                      create_authorization_log_history(v_rowid_log,puser_id,pUserid2,plog_status,pdecline_reason,presult,pstatuscode,perrmsg);
                      pstatuscode := c_action_status_del;
                END IF;
            END IF;
         END LOOP;         
         CLOSE unauthorize_cur;
         presult := null;
       EXCEPTION
         WHEN NO_data_found THEN
              perrmsg := 'NO Data Found!';
              pstatuscode := c_action_status_del;
  END authorization_decline_by_queue_id;
  --------------------------------------------------------------------------------------------------------
  PROCEDURE create_authorization_log_history(prowid            IN cp_authorization_log.table_rowid%TYPE,
                                             puser_id          IN cp_authorization_log.make_by%TYPE,
                                             puser_id2         IN cp_authorization_log.make_by%TYPE, 
                                             plog_status       IN cp_authorization_log.log_status%TYPE,
                                             pdecline_reason   IN cp_authorization_log.reason_decline%TYPE,                                       
                                             presult      OUT cp_menu_master.menu_id%TYPE,
                                             pstatuscode  OUT cp_menu_master.menu_id%TYPE,
                                             perrmsg      OUT cp_menu_master.menu_title%TYPE) IS
    
    v_user_id      "AspNetUsers"."Id"%TYPE;
    v_result_count NUMBER(2) := 0;
    auth_hist      cp_authorization_log_hist%rowtype;
    BEGIN 
      dbms_output.put_line(prowid);  
       SELECT COUNT(*)
          INTO v_result_count
          FROM cp_authorization_log t
         WHERE rowid = prowid;   
       IF v_result_count = 0 THEN
          err.raise_error('Failed to create authorization history !');
        END IF;
       IF v_result_count > 0 THEN
           
           SELECT t.*
             INTO auth_hist
             FROM cp_authorization_log t
            WHERE rowid = prowid;
           
           INSERT 
             INTO cp_authorization_log_hist t
                ( t.module_id,    
                  t.queue_id,  
                  t.menu_id, 
                  t.table_name,    
                  t.table_rowid,  
                  t.column_name,
                  t.data_type, 
                  t.old_value,   
                  t.new_value,  
                  t.action_status,   
                  t.remarks,   
                  t.make_by,  
                  t.make_dt,
                  t.auth_1st_by,
                  t.auth_2nd_by,
                  t.auth_1st_dt,
                  t.auth_2nd_dt,
                  t.primary_table_flag,
                  t.log_status,
                  t.reason_decline
                )
          VALUES( 
                  auth_hist.module_id,    
                  auth_hist.queue_id,  
                  auth_hist.menu_id, 
                  auth_hist.table_name,    
                  auth_hist.table_rowid,  
                  auth_hist.column_name,
                  auth_hist.data_type, 
                  auth_hist.old_value,   
                  auth_hist.new_value,  
                  auth_hist.action_status,   
                  auth_hist.remarks,   
                  auth_hist.make_by,  
                  auth_hist.make_dt,
                  puser_id,
                  puser_id2,
                  sysdate,
                  sysdate,
                  auth_hist.primary_table_flag,
                  plog_status,
                  pdecline_reason
                )
                RETURNING ROWID INTO presult;
          IF presult IS NOT NULL THEN
            DELETE 
              FROM cp_authorization_log
             WHERE rowid = prowid; 
          END IF;
       END IF;
     EXCEPTION
      WHEN no_data_found THEN
         perrmsg := 'Failed to create authorization history !';
  END create_authorization_log_history;
  --------------------------------------------------------------------------------------------------------
  FUNCTION get_object_before_auth(ptable_name     IN NVARCHAR2,
                                  pprocedure_type IN NVARCHAR2,
                                  db_name         OUT NVARCHAR2) RETURN NVARCHAR2

   IS

    v_object_name VARCHAR2(300);
    v_db_name VARCHAR2(300);
  BEGIN

    BEGIN

      SELECT upper(r.procdure_nm), upper(r.db_name)
        INTO v_object_name, db_name
        FROM cp_authorization_procedures r
       WHERE upper(r.table_name) = upper(ptable_name)
         AND upper(r.proc_type) = upper(pprocedure_type);
    EXCEPTION
      WHEN OTHERS THEN
        v_object_name := NULL;
    END;

    IF v_object_name IS NOT NULL THEN

      BEGIN

        SELECT upper(t.object_name || '.' || t.procedure_name)
          INTO v_object_name
          FROM user_procedures t
         WHERE upper(t.object_name || '.' || t.procedure_name) =
               upper(v_object_name);

      EXCEPTION
        WHEN OTHERS THEN
          v_object_name := NULL;
      END;

    END IF;

    RETURN v_object_name;
  EXCEPTION
    WHEN no_data_found THEN
      RETURN NULL;
  END get_object_before_auth;
 --------------------------------------------------------------------------------------------------------
END CP_ADMIN;
/
