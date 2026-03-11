using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class get_bankGuarantee_info: BaseModel
    {

        #region Fields
        private long _guarantee_id;
        private string _branch_id;
        private string _branch_name;
        private string _appl_cust_id;
        private string _appl_cust_name;
        private string _appl_cust_grp_id;
        private string _appl_cust_grp_name;
        private string _benf_name;
        private string _benf_cust_add;
        private string _benf_cust_country;
        private string _benf_cust_country_name;
        private string _gur_prd_id;
        private string _gur_prd_name;
        private string _gur_type_id;
        private string _gur_type_name;
        private string _issue_date;
        private string _exp_date;
        private string _currency_id;
        private string _currency_name;
        private decimal _issued_amount_ccy;
        private decimal _issued_amount_lcy;
        private decimal _outstanding;
        private decimal _liability_issued;
        private decimal _liability_reversed;
        private decimal _margin_paid_amt;
        private decimal _refunded_margin_amt;
        private string _settlement_date;
        private string _make_by;
        #endregion Fields


        #region properties
        public long guarantee_id
        {
            get { return _guarantee_id; }
            set { _guarantee_id = value; }
        }
        public string branch_id
        {
            get { return _branch_id; }
            set { _branch_id = value; }
        }
        public string branch_name
        {
            get { return _branch_name; }
            set { _branch_name = value; }
        }
        public string appl_cust_id
        {
            get { return _appl_cust_id; }
            set { _appl_cust_id = value; }
        }
        public string appl_cust_name
        {
            get { return _appl_cust_name; }
            set { _appl_cust_name = value; }
        }

        public string appl_cust_grp_id
        {
            get { return _appl_cust_grp_id; }
            set { _appl_cust_grp_id = value; }
        }
        public string appl_cust_grp_name
        {
            get { return _appl_cust_grp_name; }
            set { _appl_cust_grp_name = value; }
        }

        public string benf_name
        {
            get { return _benf_name; }
            set { _benf_name = value; }
        }
        public string benf_cust_add
        {
            get { return _benf_cust_add; }
            set { _benf_cust_add = value; }

        }
        public string benf_cust_country
        {
            get { return _benf_cust_country; }
            set { _benf_cust_country = value; }
        }
        public string benf_cust_country_name
        {
            get { return _benf_cust_country_name; }
            set { _benf_cust_country_name = value; }
        }
        public string gur_prd_id
        {
            get { return _gur_prd_id; }
            set { _gur_prd_id = value; }
        }
        public string gur_prd_name
        {
            get { return _gur_prd_name; }
            set { _gur_prd_name = value; }
        }
        public string gur_type_id
        {
            get { return _gur_type_id; }
            set { _gur_type_id = value; }
        }
        public string gur_type_name
        {
            get { return _gur_type_name; }
            set { _gur_type_name = value; }
        }

        public string issue_date
        {
            get { return _issue_date; }
            set { _issue_date = value; }
        }
        public string exp_date
        {
            get { return _exp_date; }
            set { _exp_date = value; }
        }
        public string currency_id
        {
            get { return _currency_id; }
            set { _currency_id = value; }
        }
        public string currency_name
        {
            get { return _currency_name; }
            set { _currency_name = value; }
        }

        public decimal issued_amount_ccy
        {
            get { return _issued_amount_ccy; }
            set { _issued_amount_ccy = value; }
        }
        public decimal issued_amount_lcy
        {
            get { return _issued_amount_lcy; }
            set { _issued_amount_lcy = value; }
        }
        public decimal outstanding
        {
            get { return _outstanding; }
            set { _outstanding = value; }
        }

        public decimal liability_issued
        {
            get { return _liability_issued; }
            set { _liability_issued = value; }
        }
        public decimal liability_reversed
        {
            get { return _liability_reversed; }
            set { _liability_reversed = value; }
        }
        public decimal margin_paid_amt
        {
            get { return _margin_paid_amt; }
            set { _margin_paid_amt = value; }
        }
        public decimal refunded_margin_amt
        {
            get { return _refunded_margin_amt; }
            set { _refunded_margin_amt = value; }
        }
        public string settlement_date
        {
            get { return _settlement_date; }
            set { _settlement_date = value; }
        }
        public string make_by
        {
            get { return _make_by; }
            set { _make_by = value; }
        }

        #endregion properties

        public get_bankGuarantee_info()
        {
            _guarantee_id = 0;
            _branch_id = string.Empty;
            _branch_name = string.Empty;
            _appl_cust_id = string.Empty;
            _appl_cust_name = string.Empty;
            _appl_cust_grp_id = string.Empty;
            _benf_name = string.Empty;
            _benf_cust_add = string.Empty;
            _benf_cust_country = string.Empty;
            _gur_prd_id = string.Empty;
            _gur_prd_name = string.Empty;
            _gur_type_id = string.Empty;
            _gur_type_name = string.Empty;
            _issue_date = string.Empty;
            _exp_date = string.Empty;
            _currency_id = string.Empty;
            _currency_name = string.Empty;
            _issued_amount_ccy = 0;
            _issued_amount_lcy = 0;
            _outstanding = 0;
            _liability_issued = 0;
            _liability_reversed = 0;
            _margin_paid_amt = 0;
            _refunded_margin_amt = 0;
            _settlement_date = string.Empty;
            _make_by = string.Empty;
            table_name = "cmis_crp_guarantee_info";
            primary_table_column = "guarantee_id";
        }
    }
}
