/*
 * Created by SharpDevelop.
 * User: emirb
 * Date: 11.07.2023
 * Time: 15:25
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Student_Managment_System
{
	
	public class Student
	{
		private string Stu_Name;
		private string Stu_Email;
		private string Stu_Class;
		private string Stu_ID;
		private string Stu_Age;
		private string Stu_Gender;
		
		public string GetName(){
			return Stu_Name;
		}
		public void SetName(string name){
			Stu_Name = name;
		}
		
		public string GetEmail(){
			return Stu_Email;
		}
		public void SetEmail(string email){
			Stu_Email= email+"@school.com";
		}
		
		public string GetClass(){
			return Stu_Class;
		}
		public void SetClass(string clas){
			Stu_Class= clas;
		}
		
		public string GetID(){
			return Stu_ID;
		}
		public void SetID(string id){
			Stu_ID= id;
		}
		
		public string GetAge(){
			return Stu_Age;
		}
		public void SetAge(string age){
			Stu_Age= age;
		}
		
		public string GetGender(){
			return Stu_Gender;
		}
		public void SetGender(string gender){
			Stu_Gender= gender;
		}
		public Student(string name, string email, string clas , string id , string age, string gender)
		{
			Stu_Name = name;
			Stu_Email = email;
			Stu_Class = clas;
			Stu_ID = id;
			Stu_Age = age;
			Stu_Gender = gender;
		}
		
		public Student()
		{
			Stu_Name = " ";
			Stu_Email = " ";
			Stu_Class = " ";
			Stu_ID = " ";
			Stu_Age = " ";
			Stu_Gender = " ";
		}
		
		
		
	}
}
