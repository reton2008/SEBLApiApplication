using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class get_rbs_cb_report_info: BaseModel
    {
        public int TemplateId { get; set; }
        public int SheetId { get; set; }


        public int FieldId { get; set; }
        public string CoaLevel1 { get; set; }
        public string CoaLevel2 { get; set; }
        public string CoaLevel3 { get; set; }
        public string CoaLevel4 { get; set; }
        public string CoaLevel5 { get; set; }
        public string CoaLevel6 { get; set; }
        public string CoaLevel7 { get; set; }

        public decimal Amount { get; set; }

        public string Explanation { get; set; }
        public string Notes { get; set; }

        public int CoaId { get; set; }

        public int SysGenFlag { get; set; }
        public int EnableFlag { get; set; }

        public string EmpDeptId { get; set; }
        public bool IsDeptMatched { get; set; }



        public int Serial { get; set; }
        public string Name_Of_Group { get; set; }
        public string Name_Of_Depositor { get; set; }
        public DateOnly Onboarding_Date { get; set; }
        public int Cif { get; set; }
        public string type_of_depositor { get; set; }
        public string account_status { get; set; }
        public string relationship_with_bank { get; set; }

        public decimal Current_Deposit { get; set; }
        public decimal Snd_Deposit { get; set; }
        public decimal Term_Deposit { get; set; }
        public decimal other_deposit { get; set; }

        public decimal Weighted_Avg_Int_Rate { get; set; }
        public int No_Of_Salary_Acc_Linked { get; set; }
        public decimal Total_Deposit_By_Employees { get; set; }
    }
}
