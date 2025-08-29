<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Dbord.login.Login" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <!-- Google Font: Source Sans Pro -->
    <link rel="stylesheet" href="https://fonts.googleapis.com/css?family=Source+Sans+Pro:300,400,400i,700&display=fallback"/>
    <!-- Font Awesome -->
    <link rel="stylesheet" href="~/Assets/plugins/fontawesome-free/css/all.min.css"/>
    <!-- icheck bootstrap -->
    <link rel="stylesheet" href="~/Assets/plugins/icheck-bootstrap/icheck-bootstrap.min.css"/>
    <!-- Theme style -->
    <link rel="stylesheet" href="~/Assets/dist/css/adminlte.min.css"/>
    <!-- Glassmorphism theme -->
    <link rel="stylesheet" href="~/Assets/dist/css/glass.css"/>
    <link href="~/Assets/Scripts/sweetalert.css" rel="stylesheet" />
    <style>
    #loader {
        position: fixed;
        inset: 0;
        z-index: 9999;
        display: none; /* default hidden */
        align-items: center;
        justify-content: center;
        background: rgba(3, 7, 18, 0.45);
        backdrop-filter: blur(6px);
        -webkit-backdrop-filter: blur(6px);
        transition: opacity .2s ease;
    }

    #loader.show { display: flex; opacity: 1; }

    .loader {
        width: 72px;
        height: 72px;
        border-radius: 50%;
        background:
          conic-gradient(from 0deg, #6366F1, #8B5CF6, #EC4899, #22C55E, #6366F1) border-box;
        -webkit-mask:
          radial-gradient(farthest-side, #0000 calc(100% - 12px), #000 calc(100% - 12px)) content-box,
          linear-gradient(#000 0 0) padding-box;
        -webkit-mask-composite: xor;
                mask-composite: exclude;
        animation: spin 1s linear infinite;
        box-shadow: 0 10px 30px rgba(0,0,0,0.35);
    }

    @keyframes spin { to { transform: rotate(1turn); } }
</style>
</head>
<body class="hold-transition login-page">
    <form id="form1" runat="server">
      <div class="login-box">
  <!-- /.login-logo -->
  <div class="card glass accent-blue">
    <div class="card-body login-card-body">
      <p class="login-box-msg" style="color:#fff">Login</p>
        <div class="input-group mb-3">
          <asp:TextBox ID="txtEmail" runat="server" class="form-control" placeholder="Email"></asp:TextBox>
          <div class="input-group-append">
            <div class="input-group-text">
              <span class="fas fa-envelope"></span>
            </div>
          </div>
        </div>
        <div class="input-group mb-3">
                   <asp:TextBox ID="txtPassword" runat="server" class="form-control" placeholder="Password"></asp:TextBox>
          <div class="input-group-append">
            <div class="input-group-text">
              <span class="fas fa-lock"></span>
            </div>
          </div>
        </div>
        <div class="row">
          <div class="col-12">
            <div class="icheck-primary">
            <!-- Captcha -->
<img src='<%= ResolveUrl("~/helpers/Captcha.ashx") %>' id="imgCaptcha" alt="captcha" />
<a href="javascript:void(0);" onclick="refreshCaptcha()">Refresh</a>
<asp:TextBox ID="txtCaptcha" runat="server" CssClass="form-control" Placeholder="Enter Captcha"></asp:TextBox>
<script type="text/javascript">
    function refreshCaptcha() {
        document.getElementById("imgCaptcha").src =
            '<%= ResolveUrl("~/helpers/Captcha.ashx") %>?t=' + new Date().getTime();
    }
</script>
</div>
          </div>
          <div class="col-4">
              <asp:Button ID="btnSignIn" runat="server" Text="Sign In" CssClass="btn btn-primary" OnClick="btnSignIn_Click" />
          </div>
        </div>
   
    </div>
  </div>
</div>
        <div id="loader" style="display:none;">
    <div class="loader"></div>
</div>
  <!-- Bootstrap 4 -->
  <!-- AdminLTE App -->
  <script src="~/Assets/Scripts/jquery.unobtrusive-ajax.min.js"></script>
  <script src="~/Assets/Scripts/sweetalert.js"></script>
  <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
  <script src="~/Assets/plugins/jquery-validation/jquery.validate.min.js"></script>
  <script src="~/Assets/plugins/jquery-validation/additional-methods.min.js"></script>
  <script src="<%= ResolveUrl("~/Assets/plugins/jquery/jquery.min.js") %>"></script>
<script src="<%= ResolveUrl("~/Assets/plugins/bootstrap/js/bootstrap.bundle.min.js") %>"></script>
<script src="<%= ResolveUrl("~/Assets/dist/js/adminlte.min.js") %>"></script>
        <script type="text/javascript">
            (function () {
                var form = document.getElementById('form1');
                if (!form) return;
                form.addEventListener('submit', function () {
                    var loader = document.getElementById('loader');
                    if (loader) {
                        loader.classList.add('show');
                        loader.style.display = 'flex';
                    }
                });
            })();
        </script>
    </form>

</body>
</html>
