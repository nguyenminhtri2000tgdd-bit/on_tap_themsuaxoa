<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QLNhanVien.aspx.cs" Inherits="on_tap_themsuaxoa.QLNhanVien" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>QUẢN LÝ NHÂN VIÊN</h2>
            <h3>Thông tin nhân viên</h3>

            Mã nhân viên:
            <asp:TextBox ID="txtMaNV" runat="server"></asp:TextBox>
            <br />

            Họ:
            <asp:TextBox ID="txtHoNV" runat="server"></asp:TextBox>
            <br />

            Tên:
            <asp:TextBox ID="txtTenNV" runat="server"></asp:TextBox>
            <br />

            Lương:
            <asp:TextBox ID="txtLuong" runat="server"></asp:TextBox>
            <br />

            Giới tính:
            <asp:DropDownList ID="ddlPhai" runat="server">
                <asp:ListItem Value="Nam">Nam</asp:ListItem>
                <asp:ListItem Value="Nu">Nữ</asp:ListItem>            
            </asp:DropDownList>
            <br />

            Ngày sinh:
            <asp:TextBox ID="txtNgaySinh" runat="server" TextMode="Date"></asp:TextBox>
            <br />

            Chức vụ:
            <asp:DropDownList ID="ddlChucVu" runat="server"></asp:DropDownList>
            <br />

            Bộ phận:
            <asp:DropDownList ID="ddlBoPhan" runat="server"></asp:DropDownList>
            <br />

            <asp:Button ID="btnThem" runat="server" Text="Thêm" OnClick="btnThem_Click" />
            <asp:Button ID="btnSua" runat="server" Text="Sửa" />
            <asp:Button ID="btnXoa" runat="server" Text="Xóa" />
            <asp:Button ID="btnMoi" runat="server" Text="Thêm mới" />
            <br />
            <asp:Label ID="lblKetQua" runat="server" Text=""></asp:Label>
            <br />
            
            <h3>Tìm kiếm nhân viên</h3>
            <asp:TextBox ID="txtTimKiem" runat="server" placeholder="Nhập mã hoặc tên nhân viên"></asp:TextBox>
            <asp:DropDownList ID="ddlLocBoPhan" runat="server"></asp:DropDownList>
            <asp:Button ID="btnTim" runat="server" Text="Tìm kiếm" />
            <br /><br />

            <h3>Danh sách nhân viên</h3>
            <asp:GridView ID="gvNhanVien" runat="server" 
                AutoGenerateColumns="False" BorderWidth="1px" 
                CellPadding="5" DataKeyNames="MaNV" OnSelectedIndexChanged="gvNhanVien_SelectedIndexChanged">
                <Columns>
                    <asp:CommandField ButtonType="Button" SelectText="Chọn" ShowSelectButton="True" />
                    <asp:BoundField DataField="MaNV" HeaderText="Mã NV" />
                    <asp:BoundField DataField="HoNV" HeaderText="Họ NV" />
                    <asp:BoundField DataField="TenNV" HeaderText="Tên NV" />
                    <asp:BoundField DataField="Luong" HeaderText="Lương" />
                    <asp:BoundField DataField="Phai" HeaderText="Giới tính" />
                    <asp:BoundField DataField="NgaySinh" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Ngày sinh" />
                    <asp:BoundField DataField="MaCV" HeaderText="Mã chức vụ" />
                    <asp:BoundField DataField="MaBP" HeaderText="Mã bộ phận" />
                </Columns>


            </asp:GridView>
        </div>
    </form>
</body>
</html>
