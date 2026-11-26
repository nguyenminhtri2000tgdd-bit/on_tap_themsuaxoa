using on_tap_themsuaxoa.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace on_tap_themsuaxoa
{
    public partial class QLNhanVien : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDropDown();
                LoadData();
            }
        }

        private void LoadData()
        {
            using (QLNVEntities db = new QLNVEntities())
            {
                gvNhanVien.DataSource = db.NhanViens.ToList();
                gvNhanVien.DataBind();
            }
        }

        private void LoadDropDown()
        {
            using (QLNVEntities db = new QLNVEntities())
            {
                ddlChucVu.DataSource = db.ChucVus.ToList();
                ddlChucVu.DataTextField = "TenCV";
                ddlChucVu.DataValueField = "MaCV";
                ddlChucVu.DataBind();

                ddlBoPhan.DataSource = db.Bophans.ToList();
                ddlBoPhan.DataTextField = "TenBP";
                ddlBoPhan.DataValueField = "MaBP";
                ddlBoPhan.DataBind();

                ddlLocBoPhan.DataSource = db.Bophans.ToList();
                ddlLocBoPhan.DataTextField = "TenBP";
                ddlLocBoPhan.DataValueField = "MaBP";
                ddlLocBoPhan.DataBind();

                ddlLocBoPhan.Items.Insert(
                    0, new System.Web.UI.WebControls.ListItem(
                        "Tất cả bộ phận", ""));
            }
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            using (QLNVEntities db = new QLNVEntities())
            {
                // Kiểm tra mã nhân viên đã tồn tại chưa
                string ma = txtMaNV.Text.Trim();

                bool tonTai = db.NhanViens.Any(x => x.MaNV == ma);

                if (tonTai)
                {
                    lblKetQua.Text = "Mã nhân viên đã tồn tại!";
                    lblKetQua.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                // Tạo đối tượng nhân viên mới
                NhanVien nv = new NhanVien();

                nv.MaNV = ma;
                nv.HoNV = txtHoNV.Text.Trim();
                nv.TenNV = txtTenNV.Text.Trim();

                nv.Luong = string.IsNullOrWhiteSpace(txtLuong.Text)
                    ? (double?)null
                    : double.Parse(txtLuong.Text);

                nv.Phai = ddlPhai.SelectedValue;

                nv.NgaySinh = string.IsNullOrWhiteSpace(txtNgaySinh.Text)
                    ? (DateTime?)null
                    : DateTime.Parse(txtNgaySinh.Text);

                nv.MaCV = ddlChucVu.SelectedValue;
                nv.MaBP = ddlBoPhan.SelectedValue;

                // Thêm vào bảng
                db.NhanViens.Add(nv);

                // Lưu xuống SQL Server
                db.SaveChanges();
            }

            LoadData();
            lblKetQua.Text = "Thêm nhân viên thành công";
            lblKetQua.ForeColor = System.Drawing.Color.Green;
        }

        protected void gvNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            string ma = gvNhanVien.SelectedDataKey.Value.ToString();

            using (QLNVEntities db = new QLNVEntities())
            {
                NhanVien nv = db.NhanViens
                    .FirstOrDefault(x => x.MaNV == ma);

                if (nv != null)
                {
                    txtMaNV.Text = nv.MaNV;
                    txtHoNV.Text = nv.HoNV;
                    txtTenNV.Text = nv.TenNV;

                    txtLuong.Text = nv.Luong.HasValue
                        ? nv.Luong.Value.ToString()
                        : "";

                    ddlPhai.SelectedValue = nv.Phai;

                    txtNgaySinh.Text = nv.NgaySinh.HasValue
                        ? nv.NgaySinh.Value.ToString("yyyy-MM-dd")
                        : "";

                    ddlChucVu.SelectedValue = nv.MaCV;
                    ddlBoPhan.SelectedValue = nv.MaBP;
                }
            }
        }
    }
}