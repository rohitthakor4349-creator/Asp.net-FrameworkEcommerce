<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddImageForm.aspx.cs" Inherits="AddImageForm" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="	https://cdn.jsdelivr.net/npm/bootstrap@5.3.6/dist/css/bootstrap.min.css" rel="stylesheet" />

</head>
<body>
    <form id="form1" runat="server">
        <div class="container-fluid">
            <div class="row d-flex justify-contant-center align-item-center">
                <div class="col-xl-6 col-xxl-12">
                    <div class="card">
                        <div class="card-header">
                            <h4 class="card-title fs-5">Add Image</h4>
                        <asp:HyperLink ID="HyperLink2" NavigateUrl="ProductForm.aspx" CssClass="fs-6 btnadd float-right text-center btn  btn-primary text-light " Width="100px" runat="server"><< Back</asp:HyperLink>

                        </div>
                        <div class="card-body">
                            <div class="basic-form">
                                <div class="mb-3">
                                    <label for="exampleInputPassword1" class="form-label fs-6">Status</label>
                                    <br />
                                    <asp:DropDownList ID="DropProduct" Height="35px" Width="100%" runat="server">
                                        

                                    </asp:DropDownList>
                                </div>
                                
                                <div class="mb-3">
                                    <label for="exampleInputEmail1" class="form-label fs-6">Product image</label><br />
                                    <asp:FileUpload ID="FileUploadImage" runat="server" />
                                    &nbsp;
                                <asp:Image ID="Image2" Width="50px" Height="50px" runat="server" />

                                </div>
                              

                                <div class="mb-3">
                                    <label for="exampleInputPassword1" class="form-label fs-6">Status</label>
                                    <br />
                                    <asp:DropDownList ID="DropStatus" Height="35px" Width="100%" runat="server">
                                        <asp:ListItem>-----Select Status------</asp:ListItem>
                                        <asp:ListItem Value="True">Active</asp:ListItem>
                                        <asp:ListItem Value="False">Deactive</asp:ListItem>

                                    </asp:DropDownList>
                                </div>
                                <div class="d-flex justify-content-center">

                                    <asp:Button Text="Save" CssClass="btn text-light  bg-primary" OnClick="btnSave_Click" runat="server" ID="btnSave" />&nbsp; &nbsp;
                                    
                                    <button type="reset" class="btn text-light  bg-danger" id="btnCancle">Cancle</button>


                                </div>

                            </div>  
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
    <script type="" src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.6/dist/js/bootstrap.bundle.min.js"></script>

</body>
</html>
