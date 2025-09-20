/*
 * Created by SharpDevelop.
 * User: emirb
 * Date: 11.07.2023
 * Time: 15:08
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Student_Managment_System
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox TextBox_Name;
		private System.Windows.Forms.TextBox TextBox_Email;
		private System.Windows.Forms.TextBox TextBox_ID;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox TextBox_Age;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.ComboBox ComboBox_Class;
		private System.Windows.Forms.DataGridView dataGridView1;
		private System.Windows.Forms.RadioButton Radio_Male;
		private System.Windows.Forms.RadioButton Radio_Female;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Button button_Save;
		private System.Windows.Forms.TextBox TextBox_Search;
		private System.Windows.Forms.Button button_Search;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column_ID;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column_Name;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column_Email;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column_Class;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column_Age;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column_Gender;
		private System.Windows.Forms.ComboBox ComboBox_Choose;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Label Label_NumberOfStudents;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.TextBox_Name = new System.Windows.Forms.TextBox();
			this.TextBox_Email = new System.Windows.Forms.TextBox();
			this.TextBox_ID = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.TextBox_Age = new System.Windows.Forms.TextBox();
			this.label5 = new System.Windows.Forms.Label();
			this.ComboBox_Class = new System.Windows.Forms.ComboBox();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.Column_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column_Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column_Class = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column_Age = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column_Gender = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Radio_Male = new System.Windows.Forms.RadioButton();
			this.Radio_Female = new System.Windows.Forms.RadioButton();
			this.label6 = new System.Windows.Forms.Label();
			this.button_Save = new System.Windows.Forms.Button();
			this.TextBox_Search = new System.Windows.Forms.TextBox();
			this.button_Search = new System.Windows.Forms.Button();
			this.ComboBox_Choose = new System.Windows.Forms.ComboBox();
			this.label7 = new System.Windows.Forms.Label();
			this.Label_NumberOfStudents = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(33, 33);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(57, 15);
			this.label1.TabIndex = 0;
			this.label1.Text = "Name";
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(34, 73);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(63, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "Email";
			// 
			// TextBox_Name
			// 
			this.TextBox_Name.Location = new System.Drawing.Point(78, 30);
			this.TextBox_Name.Name = "TextBox_Name";
			this.TextBox_Name.Size = new System.Drawing.Size(105, 20);
			this.TextBox_Name.TabIndex = 2;
			// 
			// TextBox_Email
			// 
			this.TextBox_Email.Location = new System.Drawing.Point(78, 71);
			this.TextBox_Email.Name = "TextBox_Email";
			this.TextBox_Email.Size = new System.Drawing.Size(105, 20);
			this.TextBox_Email.TabIndex = 3;
			// 
			// TextBox_ID
			// 
			this.TextBox_ID.Location = new System.Drawing.Point(272, 30);
			this.TextBox_ID.Name = "TextBox_ID";
			this.TextBox_ID.Size = new System.Drawing.Size(105, 20);
			this.TextBox_ID.TabIndex = 5;
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(227, 35);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(57, 15);
			this.label3.TabIndex = 4;
			this.label3.Text = "ID";
			// 
			// label4
			// 
			this.label4.Location = new System.Drawing.Point(396, 33);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(57, 15);
			this.label4.TabIndex = 6;
			this.label4.Text = "Class";
			// 
			// TextBox_Age
			// 
			this.TextBox_Age.Location = new System.Drawing.Point(272, 71);
			this.TextBox_Age.Name = "TextBox_Age";
			this.TextBox_Age.Size = new System.Drawing.Size(105, 20);
			this.TextBox_Age.TabIndex = 9;
			// 
			// label5
			// 
			this.label5.Location = new System.Drawing.Point(227, 74);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(57, 15);
			this.label5.TabIndex = 8;
			this.label5.Text = "Age";
			// 
			// ComboBox_Class
			// 
			this.ComboBox_Class.FormattingEnabled = true;
			this.ComboBox_Class.Items.AddRange(new object[] {
			"Prep",
			"1",
			"2",
			"3",
			"4",
			"Gra",
			"Dismissed"});
			this.ComboBox_Class.Location = new System.Drawing.Point(433, 30);
			this.ComboBox_Class.Name = "ComboBox_Class";
			this.ComboBox_Class.Size = new System.Drawing.Size(59, 21);
			this.ComboBox_Class.TabIndex = 10;
			// 
			// dataGridView1
			// 
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
			this.Column_ID,
			this.Column_Name,
			this.Column_Email,
			this.Column_Class,
			this.Column_Age,
			this.Column_Gender});
			this.dataGridView1.Location = new System.Drawing.Point(62, 112);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.Size = new System.Drawing.Size(727, 202);
			this.dataGridView1.TabIndex = 11;
			// 
			// Column_ID
			// 
			this.Column_ID.HeaderText = "ID";
			this.Column_ID.Name = "Column_ID";
			// 
			// Column_Name
			// 
			this.Column_Name.HeaderText = "Name";
			this.Column_Name.Name = "Column_Name";
			// 
			// Column_Email
			// 
			this.Column_Email.HeaderText = "Email";
			this.Column_Email.Name = "Column_Email";
			// 
			// Column_Class
			// 
			this.Column_Class.HeaderText = "Class";
			this.Column_Class.Name = "Column_Class";
			// 
			// Column_Age
			// 
			this.Column_Age.HeaderText = "Age";
			this.Column_Age.Name = "Column_Age";
			// 
			// Column_Gender
			// 
			this.Column_Gender.HeaderText = "Gender";
			this.Column_Gender.Name = "Column_Gender";
			// 
			// Radio_Male
			// 
			this.Radio_Male.Location = new System.Drawing.Point(510, 25);
			this.Radio_Male.Name = "Radio_Male";
			this.Radio_Male.Size = new System.Drawing.Size(63, 29);
			this.Radio_Male.TabIndex = 12;
			this.Radio_Male.TabStop = true;
			this.Radio_Male.Text = "Male";
			this.Radio_Male.UseVisualStyleBackColor = true;
			// 
			// Radio_Female
			// 
			this.Radio_Female.Location = new System.Drawing.Point(571, 30);
			this.Radio_Female.Name = "Radio_Female";
			this.Radio_Female.Size = new System.Drawing.Size(61, 21);
			this.Radio_Female.TabIndex = 13;
			this.Radio_Female.TabStop = true;
			this.Radio_Female.Text = "Female";
			this.Radio_Female.UseVisualStyleBackColor = true;
			// 
			// label6
			// 
			this.label6.Location = new System.Drawing.Point(510, 12);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(43, 18);
			this.label6.TabIndex = 14;
			this.label6.Text = "Gender";
			// 
			// button_Save
			// 
			this.button_Save.Location = new System.Drawing.Point(396, 75);
			this.button_Save.Name = "button_Save";
			this.button_Save.Size = new System.Drawing.Size(121, 21);
			this.button_Save.TabIndex = 15;
			this.button_Save.Text = "Save";
			this.button_Save.UseVisualStyleBackColor = true;
			this.button_Save.Click += new System.EventHandler(this.Button1Click);
			// 
			// TextBox_Search
			// 
			this.TextBox_Search.Location = new System.Drawing.Point(648, 35);
			this.TextBox_Search.Name = "TextBox_Search";
			this.TextBox_Search.Size = new System.Drawing.Size(91, 20);
			this.TextBox_Search.TabIndex = 16;
			// 
			// button_Search
			// 
			this.button_Search.Location = new System.Drawing.Point(745, 35);
			this.button_Search.Name = "button_Search";
			this.button_Search.Size = new System.Drawing.Size(85, 21);
			this.button_Search.TabIndex = 17;
			this.button_Search.Text = "Search";
			this.button_Search.UseVisualStyleBackColor = true;
			this.button_Search.Click += new System.EventHandler(this.Button2Click);
			// 
			// ComboBox_Choose
			// 
			this.ComboBox_Choose.FormattingEnabled = true;
			this.ComboBox_Choose.Items.AddRange(new object[] {
			"ID",
			"Name",
			"Email"});
			this.ComboBox_Choose.Location = new System.Drawing.Point(765, 8);
			this.ComboBox_Choose.Name = "ComboBox_Choose";
			this.ComboBox_Choose.Size = new System.Drawing.Size(59, 21);
			this.ComboBox_Choose.TabIndex = 18;
			// 
			// label7
			// 
			this.label7.Location = new System.Drawing.Point(638, 11);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(121, 19);
			this.label7.TabIndex = 19;
			this.label7.Text = "Choose Search Element";
			// 
			// Label_NumberOfStudents
			// 
			this.Label_NumberOfStudents.Location = new System.Drawing.Point(523, 75);
			this.Label_NumberOfStudents.Name = "Label_NumberOfStudents";
			this.Label_NumberOfStudents.Size = new System.Drawing.Size(30, 21);
			this.Label_NumberOfStudents.TabIndex = 20;
			this.Label_NumberOfStudents.Text = "0";
			this.Label_NumberOfStudents.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(859, 331);
			this.Controls.Add(this.Label_NumberOfStudents);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.ComboBox_Choose);
			this.Controls.Add(this.button_Search);
			this.Controls.Add(this.TextBox_Search);
			this.Controls.Add(this.button_Save);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.Radio_Female);
			this.Controls.Add(this.Radio_Male);
			this.Controls.Add(this.dataGridView1);
			this.Controls.Add(this.ComboBox_Class);
			this.Controls.Add(this.TextBox_Age);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.TextBox_ID);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.TextBox_Email);
			this.Controls.Add(this.TextBox_Name);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Name = "MainForm";
			this.Text = "Student Managment System";
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
