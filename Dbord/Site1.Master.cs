using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Dbord
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Evaluate data-binding expressions in master markup (for GetActive in class attributes)
            this.DataBind();

            // Dynamically set active menu item on server-side anchors
            try
            {
                var current = Request.AppRelativeCurrentExecutionFilePath;
                SetActive(FindControl("lnkDashboard") as System.Web.UI.HtmlControls.HtmlAnchor, "~/View/Admin/Dashboard.aspx", current);
                SetActive(FindControl("lnkUser") as System.Web.UI.HtmlControls.HtmlAnchor, "~/View/User/user.aspx", current);
                SetActive(FindControl("lnkShowData") as System.Web.UI.HtmlControls.HtmlAnchor, "~/View/Admin/showdata.aspx", current);
                SetActive(FindControl("lnkReport") as System.Web.UI.HtmlControls.HtmlAnchor, "~/View/User/report.aspx", current);
            }
            catch { }
        }

        // Returns " active" if the passed virtual path matches the current page
        public string GetActive(string targetVirtualPath)
        {
            try
            {
                var current = Request.Url.AbsolutePath;
                var target = ResolveUrl(targetVirtualPath);
                return string.Equals(current, target, StringComparison.OrdinalIgnoreCase) ? " active" : string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        private void SetActive(System.Web.UI.HtmlControls.HtmlAnchor anchor, string target, string current)
        {
            if (anchor == null) return;
            var targetAppRel = ResolveUrl(target);
            // Normalize both to lowercase absolute path for comparison
            var currentAbs = Request.Url.AbsolutePath.ToLowerInvariant();
            var targetAbs = new Uri(Request.Url, targetAppRel).AbsolutePath.ToLowerInvariant();
            if (string.Equals(currentAbs, targetAbs, StringComparison.OrdinalIgnoreCase))
            {
                var cls = anchor.Attributes["class"] ?? string.Empty;
                if (!cls.Contains("active")) anchor.Attributes["class"] = (cls + " active").Trim();
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            // Clear all session variables
            Session.Clear();

            // Abandon the session
            Session.Abandon();

            // Redirect to login page
            Response.Redirect("~/login/Login.aspx");
        }
    }
}