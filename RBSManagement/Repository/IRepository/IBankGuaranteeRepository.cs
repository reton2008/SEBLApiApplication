using CommonLibrary.Models;
using RBSManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Repository.IRepository
{
    public interface IBankGuaranteeRepository
    {
        List<bg_branch_info> getBranchInfoList();
        List<bg_customer_info> getCustomerInfoList();
        List<bg_customer_info> getCustomerByID(string id);
        List<bg_customer_group_info> getCustomerGroupInfoList();
        List<bg_customer_group_info> getCustomerGroupByID(string id);
        List<bg_country_info> getCustomerCountryInfoList();
        List<bg_guarantee_prd_info> getGuaranteePrdInfoList();
        List<bg_guarantee_prd_info> GetGuaranteePrdTypeInfoListByServiceType(string serviceType);
        List<bg_guarantee_prd_type_info> getGuaranteeTypeInfoList();
        List<bg_guarantee_prd_type_info> getGuaranteePrdTypeInfoListByProductId(string prd_id);
        List<bg_currency_info> getCurrencyInfoList();
        List<get_bankGuarantee_info> getBankGuaranteeDataList();
        // List<get_bankGuarantee_info> getBankGuaranteeInfo();
        QueryResult createUpdateBankGuarantee(bankGuarantee_info bankGuaranteeInfo);
        QueryResult UpdateBankGuarantee(bankGuarantee_info model);
        QueryResult DeleteBankGuarantee(decimal id);
        Task<int> IsManualEntryNeeded();
    }
}
