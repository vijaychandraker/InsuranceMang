using Dbord.helpers;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Dbord.View.Admin
{
    public partial class showdata : System.Web.UI.Page
    {
        private readonly DatabaseHelper db = new DatabaseHelper();

        protected void Page_Load(object sender, EventArgs e)
        {
            ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;

            if (!IsPostBack)
            {
                BindGrid();
            }
            else
            {
                // Maintain search text on postback
                string currentSearch = ViewState["CurrentSearch"] as string ?? "";
                if (txtSearch.Text.Trim() != currentSearch)
                {
                    txtSearch.Text = currentSearch;
                }
            }
        }

        private void BindGrid(string searchText = "")
        {
            try
            {
                DataTable dt = db.ExecuteQuery("sp_GetAllPolicies", null);

                // Apply search filter
                if (!string.IsNullOrEmpty(searchText))
                {
                    string filter = $"Convert(PolicyNo, 'System.String') LIKE '%{searchText}%' OR " +
                                    $"Name LIKE '%{searchText}%' OR " +
                                    $"Convert(VehicleNo, 'System.String') LIKE '%{searchText}%' OR " +
                                    $"CompanyName LIKE '%{searchText}%' OR " +
                                    $"CategoryName LIKE '%{searchText}%'";
                    DataRow[] filtered = dt.Select(filter);
                    dt = filtered.Length > 0 ? filtered.CopyToDataTable() : dt.Clone();
                }

                gvPolicies.DataSource = dt;
                gvPolicies.DataBind();

                // Store current search term for maintaining state
                ViewState["CurrentSearch"] = searchText;
            }
            catch (Exception ex)
            {
                ShowError("Error loading data: " + ex.Message);
            }
        }

        protected void gvPolicies_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {
                // Store current data in ViewState before setting edit mode
                DataTable currentData = GetCurrentGridData();
                ViewState["EditModeData"] = currentData;
                
                gvPolicies.EditIndex = e.NewEditIndex;
                gvPolicies.DataSource = currentData;
                gvPolicies.DataBind();
            }
            catch (Exception ex)
            {
                ShowError("Error entering edit mode: " + ex.Message);
            }
        }

        protected void gvPolicies_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            try
            {
                gvPolicies.EditIndex = -1;
                
                // Use stored data if available, otherwise reload
                if (ViewState["EditModeData"] != null)
                {
                    DataTable dt = (DataTable)ViewState["EditModeData"];
                    gvPolicies.DataSource = dt;
                    gvPolicies.DataBind();
                }
                else
                {
                    BindGrid(txtSearch.Text.Trim());
                }
            }
            catch (Exception ex)
            {
                ShowError("Error canceling edit: " + ex.Message);
            }
        }

        protected void gvPolicies_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvPolicies.DataKeys[e.RowIndex]["PolicyID"]);
                GridViewRow row = gvPolicies.Rows[e.RowIndex];

                // Validate required fields
                TextBox txtName = (TextBox)row.FindControl("txtName");
                TextBox txtPolicyNo = (TextBox)row.FindControl("txtPolicyNo");
                
                if (string.IsNullOrWhiteSpace(txtName?.Text) || string.IsNullOrWhiteSpace(txtPolicyNo?.Text))
                {
                    ShowError("Name and Policy Number are required fields.");
                    return;
                }

                // Text fields
                string Name = txtName.Text.Trim();
                string OwnerName = ((TextBox)row.FindControl("txtOwnerName"))?.Text.Trim() ?? "";
                string Address = ((TextBox)row.FindControl("txtAddress"))?.Text.Trim() ?? "";
                string VehicleNo = ((TextBox)row.FindControl("txtVehicleNo"))?.Text.Trim() ?? "";
                string Particular = ((TextBox)row.FindControl("txtParticular"))?.Text.Trim() ?? "";
                string SumInsured = ((TextBox)row.FindControl("txtSumInsured"))?.Text.Trim() ?? "0";
                string Premium = ((TextBox)row.FindControl("txtPremium"))?.Text.Trim() ?? "0";
                string NCB = ((TextBox)row.FindControl("txtNCB"))?.Text.Trim() ?? "0";
                string PolicyNo = txtPolicyNo.Text.Trim();

                DateTime.TryParse(((TextBox)row.FindControl("txtStartDate"))?.Text.Trim(), out DateTime InsuredDate);
                DateTime.TryParse(((TextBox)row.FindControl("txtEndDate"))?.Text.Trim(), out DateTime ExpireDate);

                // Dropdowns
                DropDownList ddlCompany = (DropDownList)row.FindControl("ddlCompany");
                DropDownList ddlCategory = (DropDownList)row.FindControl("ddlCategory");

                int.TryParse(ddlCompany?.SelectedValue, out int CompanyID);
                int.TryParse(ddlCategory?.SelectedValue, out int CategoryID);

                // Update DB
                SqlParameter[] parameters =
                {
                    new SqlParameter("@PolicyID", id),
                    new SqlParameter("@Name", Name),
                    new SqlParameter("@OwnerName", OwnerName),
                    new SqlParameter("@Address", Address),
                    new SqlParameter("@VehicleNo", VehicleNo),
                    new SqlParameter("@Particular", Particular),
                    new SqlParameter("@SumInsured", SumInsured),
                    new SqlParameter("@Premium", Premium),
                    new SqlParameter("@NCB", NCB),
                    new SqlParameter("@PolicyNo", PolicyNo),
                    new SqlParameter("@InsuredDate", InsuredDate == DateTime.MinValue ? (object)DBNull.Value : InsuredDate),
                    new SqlParameter("@ExpireDate", ExpireDate == DateTime.MinValue ? (object)DBNull.Value : ExpireDate),
                    new SqlParameter("@CompanyID", CompanyID == 0 ? (object)DBNull.Value : CompanyID),
                    new SqlParameter("@CategoryID", CategoryID == 0 ? (object)DBNull.Value : CategoryID)
                };

                int rowsAffected = db.ExecuteNonQuery("sp_UpdatePolicyScheme", parameters);
                
                if (rowsAffected > 0)
                {
                    gvPolicies.EditIndex = -1;
                    BindGrid(txtSearch.Text.Trim());
                    ShowSuccess("Record updated successfully.");
                }
                else
                {
                    ShowError("No records were updated. Please check if the record still exists.");
                }
            }
            catch (Exception ex)
            {
                ShowError("Error updating record: " + ex.Message);
            }
        }

        protected void gvPolicies_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow &&
                (e.Row.RowState & DataControlRowState.Edit) > 0)
            {
                // Company Dropdown
                DropDownList ddlCompany = (DropDownList)e.Row.FindControl("ddlCompany");
                if (ddlCompany != null)
                {
                    DataTable dtCompany = db.ExecuteQuery("sp_GetAllCompanies", null);
                    ddlCompany.DataSource = dtCompany;
                    ddlCompany.DataTextField = "CompanyName";
                    ddlCompany.DataValueField = "c_id";
                    ddlCompany.DataBind();

                    string currentCompany = gvPolicies.DataKeys[e.Row.RowIndex]["CompanyID"].ToString();
                    if (ddlCompany.Items.FindByValue(currentCompany) != null)
                        ddlCompany.SelectedValue = currentCompany;
                }

                // Category Dropdown
                DropDownList ddlCategory = (DropDownList)e.Row.FindControl("ddlCategory");
                if (ddlCategory != null)
                {
                    DataTable dtCategory = db.ExecuteQuery("sp_GetAllCategories", null);
                    ddlCategory.DataSource = dtCategory;
                    ddlCategory.DataTextField = "CategoryName";
                    ddlCategory.DataValueField = "c_id";
                    ddlCategory.DataBind();

                    string currentCategory = gvPolicies.DataKeys[e.Row.RowIndex]["CategoryID"].ToString();
                    if (ddlCategory.Items.FindByValue(currentCategory) != null)
                        ddlCategory.SelectedValue = currentCategory;
                }
            }
        }

        protected void gvPolicies_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvPolicies.DataKeys[e.RowIndex]["PolicyID"]);
                SqlParameter[] parameters = { new SqlParameter("@PolicyID", id) };

                int rowsAffected = db.ExecuteNonQuery("sp_DeletePolicyScheme", parameters);
                
                if (rowsAffected > 0)
                {
                    BindGrid(txtSearch.Text.Trim());
                    ShowSuccess("Record deleted successfully.");
                }
                else
                {
                    ShowError("No records were deleted. The record may have already been removed.");
                }
            }
            catch (Exception ex)
            {
                ShowError("Error deleting record: " + ex.Message);
            }
        }

        protected void gvPolicies_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPolicies.PageIndex = e.NewPageIndex;
            gvPolicies.EditIndex = -1; // Cancel any edit mode when paging
            BindGrid(txtSearch.Text.Trim()); // Direct rebind instead of ViewState
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGrid(txtSearch.Text.Trim());
        }

        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            BindGrid();
        }

        private DataTable GetCurrentGridData()
        {
            try
            {
                DataTable dt = db.ExecuteQuery("sp_GetAllPolicies", null);
                
                // Apply current search filter
                string searchText = txtSearch.Text.Trim();
                if (!string.IsNullOrEmpty(searchText))
                {
                    string filter = $"Convert(PolicyNo, 'System.String') LIKE '%{searchText}%' OR " +
                                    $"Name LIKE '%{searchText}%' OR " +
                                    $"Convert(VehicleNo, 'System.String') LIKE '%{searchText}%' OR " +
                                    $"CompanyName LIKE '%{searchText}%' OR " +
                                    $"CategoryName LIKE '%{searchText}%'";
                    DataRow[] filtered = dt.Select(filter);
                    dt = filtered.Length > 0 ? filtered.CopyToDataTable() : dt.Clone();
                }
                
                return dt;
            }
            catch (Exception ex)
            {
                ShowError("Error getting current data: " + ex.Message);
                return new DataTable();
            }
        }

        // Alerts
        private void ShowSuccess(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "successAlert", $@"
                Swal.fire({{
                    icon: 'success',
                    title: 'Success',
                    text: '{message}'
                }});", true);
        }

        private void ShowError(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "errorAlert", $@"
                Swal.fire({{
                    icon: 'error',
                    title: 'Error',
                    text: '{message}'
                }});", true);
        }
    }
}
