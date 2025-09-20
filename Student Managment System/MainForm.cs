/*
 * Created by SharpDevelop.
 * User: emirb
 * Date: 11.07.2023
 * Time: 15:08
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
//using System.Data.SQLite; //DATABASE EKSİK PACKAGE  

namespace Student_Managment_System
{
	/// Find and delete function
	/// Search Function (DONE)
	/// Give the ALL number of users 
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		//Student student = new Student();
		Student []Student_List;
		int Student_List_Lenght = 0;
		
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			Student_List = new Student[111];
			for (int i = 0; i < 111; i++) {
				Student_List[i] = new Student();
			}
			
		}
		// Search Functions
		public string Student_SearchByID(string search_element){
			
			string notFound = "Not Found "; // Not Found 
			
			for (int i = 0; i < Student_List_Lenght; i++){
				//string tmp =  ;
				if (search_element.Equals(Student_List[i].GetID())){
					notFound = "Element find " +Student_List[i].GetName() ;}
				}
			return notFound ;
		}
		public string Student_SearchByName(string search_element){
			
			string notFound = "Not Found "; // Not Found 
			
			for (int i = 0; i < Student_List_Lenght; i++){
				//string tmp =  ;
				if (search_element.Equals(Student_List[i].GetName())){
					notFound = "Element find " +Student_List[i].GetID() ;}
				}
			return notFound ;
		}
		public string Student_SearchByEmail(string search_element){
			
			string notFound = "Not Found "; // Not Found 
			
			for (int i = 0; i < Student_List_Lenght; i++){
				//string tmp =  ;
				if (search_element.Equals(Student_List[i].GetEmail())){
					notFound = "Element find " +Student_List[i].GetID()+Student_List[i].GetName() ;}
				}
			return notFound ;
		}
		// SEARCH FUNCTİONS FİNİSH
		//ENTER THE DATA PART
		void Button1Click(object sender, EventArgs e)
		{
			dataGridView1.Rows.Add();
			//ID
			Student_List[Student_List_Lenght].SetID(TextBox_ID.Text.ToString());
			dataGridView1.Rows[Student_List_Lenght].Cells[0].Value = Student_List[Student_List_Lenght].GetID().ToString();
			//Name
			Student_List[Student_List_Lenght].SetName(TextBox_Name.Text.ToString());
			dataGridView1.Rows[Student_List_Lenght].Cells[1].Value =Student_List[Student_List_Lenght].GetName().ToString();
			//Email
			Student_List[Student_List_Lenght].SetEmail(TextBox_Email.Text.ToString());
			dataGridView1.Rows[Student_List_Lenght].Cells[2].Value = Student_List[Student_List_Lenght].GetEmail().ToString();
			
			//Class
			Student_List[Student_List_Lenght].SetClass(ComboBox_Class.Text.ToString());
			dataGridView1.Rows[Student_List_Lenght].Cells[3].Value = Student_List[Student_List_Lenght].GetClass().ToString();
			//Age
			Student_List[Student_List_Lenght].SetAge(TextBox_Age.Text.ToString());
			dataGridView1.Rows[Student_List_Lenght].Cells[4].Value = Student_List[Student_List_Lenght].GetAge().ToString();
			//Gender
			if(Radio_Male.Checked == true){
				Student_List[Student_List_Lenght].SetGender(Radio_Male.Text.ToString());
				dataGridView1.Rows[Student_List_Lenght].Cells[5].Value = Student_List[Student_List_Lenght].GetGender().ToString();
			}
			else{
				Student_List[Student_List_Lenght].SetGender(Radio_Female.Text.ToString());
				dataGridView1.Rows[Student_List_Lenght].Cells[5].Value = Student_List[Student_List_Lenght].GetGender().ToString();
			}
			Student_List_Lenght ++;
		}
		//Search Button
		void Button2Click(object sender, EventArgs e)
		{
			//Add Search
			if (ComboBox_Choose.Text.Equals("ID")) {
				MessageBox.Show(Student_SearchByID(TextBox_Search.Text));
			}
			if (ComboBox_Choose.Text.Equals("Name")) {
				MessageBox.Show(Student_SearchByName(TextBox_Search.Text)) ;
			}
			if (ComboBox_Choose.Text.Equals("Email")) {
				MessageBox.Show(Student_SearchByEmail(TextBox_Search.Text)) ;
			}
		}
				
	}
}






//void BUTTON_DENEClick(object sender, EventArgs e)
//		{
//			
//			string filePath = @"C:\Users\emirb\OneDrive\Belgeler\SharpDevelop Projects\Student Managment System\Deneme.db";
//			string connectionString = "Data Source=" + filePath;
//			using (SQLiteConnection connection = new SQLiteConnection(connectionString))
//			{	
//    			connection.Open();
//    			// Perform database operations here
//    			// ...
//    			connection.Close();
//			}
//		}
