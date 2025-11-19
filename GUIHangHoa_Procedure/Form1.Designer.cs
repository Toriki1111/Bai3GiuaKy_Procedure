    namespace GUIHangHoa_Procedure
    {
        partial class Form1
        {
            /// <summary>
            /// Required designer variable.
            /// </summary>
            private System.ComponentModel.IContainer components = null;

            /// <summary>
            /// Clean up any resources being used.
            /// </summary>
            /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
            protected override void Dispose(bool disposing)
            {
                if (disposing && (components != null))
                {
                    components.Dispose();
                }
                base.Dispose(disposing);
            }

            #region Windows Form Designer generated code

            /// <summary>
            /// Required method for Designer support - do not modify
            /// the contents of this method with the code editor.
            /// </summary>
            private void InitializeComponent()
            {
                this.components = new System.ComponentModel.Container();
                this.pictureBox1 = new System.Windows.Forms.PictureBox();
                this.Them_Button = new System.Windows.Forms.Button();
                this.Xoa_Button = new System.Windows.Forms.Button();
                this.Sua_Button = new System.Windows.Forms.Button();
                this.TimKiem_Button = new System.Windows.Forms.Button();
                this.BoQua_Button = new System.Windows.Forms.Button();
                this.Thoat_Button = new System.Windows.Forms.Button();
                this.AnhPath_Button = new System.Windows.Forms.Button();
                this.label1 = new System.Windows.Forms.Label();
                this.label2 = new System.Windows.Forms.Label();
                this.label3 = new System.Windows.Forms.Label();
                this.label4 = new System.Windows.Forms.Label();
                this.label5 = new System.Windows.Forms.Label();
                this.label6 = new System.Windows.Forms.Label();
                this.dataGridView1 = new System.Windows.Forms.DataGridView();
                
                this.MaHang_textBox = new System.Windows.Forms.TextBox();
                this.TenHang_textBox = new System.Windows.Forms.TextBox();
                this.SoLuong_textBox = new System.Windows.Forms.TextBox();
                this.GiaNhap_textBox = new System.Windows.Forms.TextBox();
                this.GiaBan_textBox = new System.Windows.Forms.TextBox();
                this.ChatLieu_comboBox = new System.Windows.Forms.ComboBox();
                this.richTextBox1 = new System.Windows.Forms.RichTextBox();
                this.richTextBox2 = new System.Windows.Forms.RichTextBox();
                this.label7 = new System.Windows.Forms.Label();
                this.label8 = new System.Windows.Forms.Label();
                this.label9 = new System.Windows.Forms.Label();
                ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
                ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
                
                this.SuspendLayout();
                // 
                // pictureBox1
                // 
                this.pictureBox1.Location = new System.Drawing.Point(879, 148);
                this.pictureBox1.Name = "pictureBox1";
                this.pictureBox1.Size = new System.Drawing.Size(327, 217);
                this.pictureBox1.TabIndex = 0;
                this.pictureBox1.TabStop = false;
                this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
                // 
                // Them_Button
                // 
                this.Them_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.Them_Button.ForeColor = System.Drawing.SystemColors.Highlight;
                this.Them_Button.Location = new System.Drawing.Point(12, 613);
                this.Them_Button.Name = "Them_Button";
                this.Them_Button.Size = new System.Drawing.Size(125, 40);
                this.Them_Button.TabIndex = 1;
                this.Them_Button.Text = "Thêm";
                this.Them_Button.UseVisualStyleBackColor = true;
                this.Them_Button.Click += new System.EventHandler(this.Them_Button_Click);
                // 
                // Xoa_Button
                // 
                this.Xoa_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.Xoa_Button.ForeColor = System.Drawing.Color.Red;
                this.Xoa_Button.Location = new System.Drawing.Point(165, 613);
                this.Xoa_Button.Name = "Xoa_Button";
                this.Xoa_Button.Size = new System.Drawing.Size(125, 40);
                this.Xoa_Button.TabIndex = 2;
                this.Xoa_Button.Text = "Xóa";
                this.Xoa_Button.UseVisualStyleBackColor = true;
                this.Xoa_Button.Click += new System.EventHandler(this.Xoa_Button_Click);
                // 
                // Sua_Button
                // 
                this.Sua_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.Sua_Button.Location = new System.Drawing.Point(313, 613);
                this.Sua_Button.Name = "Sua_Button";
                this.Sua_Button.Size = new System.Drawing.Size(125, 40);
                this.Sua_Button.TabIndex = 3;
                this.Sua_Button.Text = "Sửa";
                this.Sua_Button.UseVisualStyleBackColor = true;
                this.Sua_Button.Click += new System.EventHandler(this.Sua_Button_Click);
                // 
                // TimKiem_Button
                // 
                this.TimKiem_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.TimKiem_Button.Location = new System.Drawing.Point(460, 613);
                this.TimKiem_Button.Name = "TimKiem_Button";
                this.TimKiem_Button.Size = new System.Drawing.Size(125, 40);
                this.TimKiem_Button.TabIndex = 4;
                this.TimKiem_Button.Text = "Tìm Kiếm";
                this.TimKiem_Button.UseVisualStyleBackColor = true;
                this.TimKiem_Button.Click += new System.EventHandler(this.TimKiem_Button_Click);
                // 
                // BoQua_Button
                // 
                this.BoQua_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.BoQua_Button.Location = new System.Drawing.Point(610, 613);
                this.BoQua_Button.Name = "BoQua_Button";
                this.BoQua_Button.Size = new System.Drawing.Size(125, 40);
                this.BoQua_Button.TabIndex = 5;
                this.BoQua_Button.Text = "Bỏ Qua";
                this.BoQua_Button.UseVisualStyleBackColor = true;
                this.BoQua_Button.Click += new System.EventHandler(this.BoQua_Button_Click);
                // 
                // Thoat_Button
                // 
                this.Thoat_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.Thoat_Button.Location = new System.Drawing.Point(1048, 613);
                this.Thoat_Button.Name = "Thoat_Button";
                this.Thoat_Button.Size = new System.Drawing.Size(125, 40);
                this.Thoat_Button.TabIndex = 6;
                this.Thoat_Button.Text = "Thoát";
                this.Thoat_Button.UseVisualStyleBackColor = true;
                this.Thoat_Button.Click += new System.EventHandler(this.Thoat_Button_Click);
                // 
                // AnhPath_Button
                // 
                this.AnhPath_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.AnhPath_Button.Location = new System.Drawing.Point(879, 86);
                this.AnhPath_Button.Name = "AnhPath_Button";
                this.AnhPath_Button.Size = new System.Drawing.Size(125, 40);
                this.AnhPath_Button.TabIndex = 7;
                this.AnhPath_Button.Text = "Mở";
                this.AnhPath_Button.UseVisualStyleBackColor = true;
                this.AnhPath_Button.Click += new System.EventHandler(this.AnhPath_Button_Click);
                // 
                // label1
                // 
                this.label1.AutoSize = true;
                this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.label1.Location = new System.Drawing.Point(22, 64);
                this.label1.Name = "label1";
                this.label1.Size = new System.Drawing.Size(115, 29);
                this.label1.TabIndex = 8;
                this.label1.Text = "Mã Hàng:";
                // 
                // label2
                // 
                this.label2.AutoSize = true;
                this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.label2.Location = new System.Drawing.Point(22, 117);
                this.label2.Name = "label2";
                this.label2.Size = new System.Drawing.Size(125, 29);
                this.label2.TabIndex = 9;
                this.label2.Text = "Tên Hàng:";
                // 
                // label3
                // 
                this.label3.AutoSize = true;
                this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.label3.Location = new System.Drawing.Point(22, 173);
                this.label3.Name = "label3";
                this.label3.Size = new System.Drawing.Size(120, 29);
                this.label3.TabIndex = 10;
                this.label3.Text = "Chất Liệu:";
                // 
                // label4
                // 
                this.label4.AutoSize = true;
                this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.label4.Location = new System.Drawing.Point(22, 233);
                this.label4.Name = "label4";
                this.label4.Size = new System.Drawing.Size(122, 29);
                this.label4.TabIndex = 11;
                this.label4.Text = "Số Lượng:";
                // 
                // label5
                // 
                this.label5.AutoSize = true;
                this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.label5.Location = new System.Drawing.Point(22, 285);
                this.label5.Name = "label5";
                this.label5.Size = new System.Drawing.Size(120, 29);
                this.label5.TabIndex = 12;
                this.label5.Text = "Giá Nhập:";
                // 
                // label6
                // 
                this.label6.AutoSize = true;
                this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.label6.Location = new System.Drawing.Point(22, 336);
                this.label6.Name = "label6";
                this.label6.Size = new System.Drawing.Size(104, 29);
                this.label6.TabIndex = 13;
                this.label6.Text = "Giá Bán:";
                // 
                // dataGridView1
                // 
                this.dataGridView1.AllowUserToOrderColumns = true;
                this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                this.dataGridView1.Location = new System.Drawing.Point(27, 388);
                this.dataGridView1.Name = "dataGridView1";
                this.dataGridView1.RowHeadersWidth = 51;
                this.dataGridView1.RowTemplate.Height = 24;
                this.dataGridView1.Size = new System.Drawing.Size(1157, 202);
                this.dataGridView1.TabIndex = 14;
                this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
                // 
                
                // 
                // MaHang_textBox
                // 
                this.MaHang_textBox.Location = new System.Drawing.Point(144, 70);
                this.MaHang_textBox.Name = "MaHang_textBox";
                this.MaHang_textBox.Size = new System.Drawing.Size(196, 22);
                this.MaHang_textBox.TabIndex = 15;
                this.MaHang_textBox.TextChanged += new System.EventHandler(this.MaHang_textBox_TextChanged);
                // 
                // TenHang_textBox
                // 
                this.TenHang_textBox.Location = new System.Drawing.Point(144, 124);
                this.TenHang_textBox.Name = "TenHang_textBox";
                this.TenHang_textBox.Size = new System.Drawing.Size(196, 22);
                this.TenHang_textBox.TabIndex = 16;
                this.TenHang_textBox.TextChanged += new System.EventHandler(this.TenHang_textBox_TextChanged);
                // 
                // SoLuong_textBox
                // 
                this.SoLuong_textBox.Location = new System.Drawing.Point(144, 240);
                this.SoLuong_textBox.Name = "SoLuong_textBox";
                this.SoLuong_textBox.Size = new System.Drawing.Size(196, 22);
                this.SoLuong_textBox.TabIndex = 17;
                this.SoLuong_textBox.TextChanged += new System.EventHandler(this.SoLuong_textBox_TextChanged);
                // 
                // GiaNhap_textBox
                // 
                this.GiaNhap_textBox.Location = new System.Drawing.Point(144, 292);
                this.GiaNhap_textBox.Name = "GiaNhap_textBox";
                this.GiaNhap_textBox.Size = new System.Drawing.Size(196, 22);
                this.GiaNhap_textBox.TabIndex = 18;
                this.GiaNhap_textBox.TextChanged += new System.EventHandler(this.GiaNhap_textBox_TextChanged);
                // 
                // GiaBan_textBox
                // 
                this.GiaBan_textBox.Location = new System.Drawing.Point(144, 336);
                this.GiaBan_textBox.Name = "GiaBan_textBox";
                this.GiaBan_textBox.Size = new System.Drawing.Size(196, 22);
                this.GiaBan_textBox.TabIndex = 19;
                this.GiaBan_textBox.TextChanged += new System.EventHandler(this.GiaBan_textBox_TextChanged);
                // 
                // ChatLieu_comboBox
                // 
                this.ChatLieu_comboBox.FormattingEnabled = true;
                this.ChatLieu_comboBox.Location = new System.Drawing.Point(144, 180);
                this.ChatLieu_comboBox.Name = "ChatLieu_comboBox";
                this.ChatLieu_comboBox.Size = new System.Drawing.Size(196, 24);
                this.ChatLieu_comboBox.TabIndex = 20;
                this.ChatLieu_comboBox.SelectedIndexChanged += new System.EventHandler(this.ChatLieu_comboBox_SelectedIndexChanged);
                // 
                // richTextBox1
                // 
                this.richTextBox1.Location = new System.Drawing.Point(397, 86);
                this.richTextBox1.Name = "richTextBox1";
                this.richTextBox1.Size = new System.Drawing.Size(425, 118);
                this.richTextBox1.TabIndex = 21;
                this.richTextBox1.Text = "";
                this.richTextBox1.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
                // 
                // richTextBox2
                // 
                this.richTextBox2.Location = new System.Drawing.Point(397, 247);
                this.richTextBox2.Name = "richTextBox2";
                this.richTextBox2.Size = new System.Drawing.Size(425, 118);
                this.richTextBox2.TabIndex = 22;
                this.richTextBox2.Text = "";
                this.richTextBox2.TextChanged += new System.EventHandler(this.richTextBox2_TextChanged);
                // 
                // label7
                // 
                this.label7.AutoSize = true;
                this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.label7.Location = new System.Drawing.Point(392, 54);
                this.label7.Name = "label7";
                this.label7.Size = new System.Drawing.Size(54, 29);
                this.label7.TabIndex = 23;
                this.label7.Text = "Ảnh";
                // 
                // label8
                // 
                this.label8.AutoSize = true;
                this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.label8.Location = new System.Drawing.Point(392, 215);
                this.label8.Name = "label8";
                this.label8.Size = new System.Drawing.Size(99, 29);
                this.label8.TabIndex = 24;
                this.label8.Text = "Ghi Chú";
                // 
                // label9
                // 
                this.label9.AutoSize = true;
                this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
                this.label9.Location = new System.Drawing.Point(384, 9);
                this.label9.Name = "label9";
                this.label9.Size = new System.Drawing.Size(319, 32);
                this.label9.TabIndex = 25;
                this.label9.Text = "DANH MỤC HÀNG HÓA";
                // 
                // Form1
                // 
                this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
                this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
                this.ClientSize = new System.Drawing.Size(1229, 737);
                this.Controls.Add(this.label9);
                this.Controls.Add(this.label8);
                this.Controls.Add(this.label7);
                this.Controls.Add(this.richTextBox2);
                this.Controls.Add(this.richTextBox1);
                this.Controls.Add(this.ChatLieu_comboBox);
                this.Controls.Add(this.GiaBan_textBox);
                this.Controls.Add(this.GiaNhap_textBox);
                this.Controls.Add(this.SoLuong_textBox);
                this.Controls.Add(this.TenHang_textBox);
                this.Controls.Add(this.MaHang_textBox);
                this.Controls.Add(this.dataGridView1);
                this.Controls.Add(this.label6);
                this.Controls.Add(this.label5);
                this.Controls.Add(this.label4);
                this.Controls.Add(this.label3);
                this.Controls.Add(this.label2);
                this.Controls.Add(this.label1);
                this.Controls.Add(this.AnhPath_Button);
                this.Controls.Add(this.Thoat_Button);
                this.Controls.Add(this.BoQua_Button);
                this.Controls.Add(this.TimKiem_Button);
                this.Controls.Add(this.Sua_Button);
                this.Controls.Add(this.Xoa_Button);
                this.Controls.Add(this.Them_Button);
                this.Controls.Add(this.pictureBox1);
                this.Name = "Form1";
                this.Text = "Form1";
                this.Load += new System.EventHandler(this.Form1_Load);
                ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
                ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
               
                this.ResumeLayout(false);
                this.PerformLayout();

            }

            #endregion

            private System.Windows.Forms.PictureBox pictureBox1;
            private System.Windows.Forms.Button Them_Button;
            private System.Windows.Forms.Button Xoa_Button;
            private System.Windows.Forms.Button Sua_Button;
            private System.Windows.Forms.Button TimKiem_Button;
            private System.Windows.Forms.Button BoQua_Button;
            private System.Windows.Forms.Button Thoat_Button;
            private System.Windows.Forms.Button AnhPath_Button;
            private System.Windows.Forms.Label label1;
            private System.Windows.Forms.Label label2;
            private System.Windows.Forms.Label label3;
            private System.Windows.Forms.Label label4;
            private System.Windows.Forms.Label label5;
            private System.Windows.Forms.Label label6;
            private System.Windows.Forms.DataGridView dataGridView1;
            private System.Windows.Forms.BindingSource qLHangHoaDataSet1BindingSource;
            private System.Windows.Forms.TextBox MaHang_textBox;
            private System.Windows.Forms.TextBox TenHang_textBox;
            private System.Windows.Forms.TextBox SoLuong_textBox;
            private System.Windows.Forms.TextBox GiaNhap_textBox;
            private System.Windows.Forms.TextBox GiaBan_textBox;
            private System.Windows.Forms.ComboBox ChatLieu_comboBox;
            private System.Windows.Forms.RichTextBox richTextBox1;
            private System.Windows.Forms.RichTextBox richTextBox2;
            private System.Windows.Forms.Label label7;
            private System.Windows.Forms.Label label8;
            private System.Windows.Forms.Label label9;
        }
    }

