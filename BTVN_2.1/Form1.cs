using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTVN_2._1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void bt1_Click_1(object sender, EventArgs e)
        {
            string ten = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            // Kiểm tra bằng SelectedIndex — an toàn hơn SelectedItem/ToString
            if (comboBox1 == null || comboBox1.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm.", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return;
            }

            string loai = comboBox1.SelectedItem.ToString();
            int soLuong = (int)numericUpDown1.Value;

            // đảm bảo DataGridView đã được khởi tạo và bật
            if (dataGridView1 == null)
            {
                MessageBox.Show("Control Danh sách sản phẩm chưa được khởi tạo.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            dataGridView1.Enabled = true;
            dataGridView1.Visible = true;
            dataGridView1.BringToFront();

            // Thêm dòng mới (không cần kiểm tra dataset)
            dataGridView1.Rows.Add(ten, loai, soLuong);

            MessageBox.Show("Đã thêm sản phẩm vào danh sách.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            bt3_Click(null, null); // làm mới input
        }

        private void bt2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng trong danh sách để xóa.", "Chưa chọn dòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            var result = MessageBox.Show("Bạn có chắc muốn xóa dòng đã chọn?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;


            dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
        }

        private void bt3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            comboBox1.SelectedIndex = -1;
            numericUpDown1.Value = numericUpDown1.Minimum;
            textBox1.Focus();
        }
    }

}
