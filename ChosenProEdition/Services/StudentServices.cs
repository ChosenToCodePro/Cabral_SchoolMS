using ProEditionFiles.Models;
using ProEditionFiles.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicStudentInfo.Services
{
    public class StudentServices
    {
        public IEnumerable<StudentModels> GetAllStudents()
        {
            StudentRepository sr = new StudentRepository();
            return sr.GetAll();
        }
        public StudentModels GetStudentById(int id)
        {
            StudentRepository sr = new StudentRepository();
            return sr.GetbyId(id);
        }
        public bool AddStudent(StudentModels student)
        {
            StudentRepository sr = new StudentRepository();
            return sr.Add(student);
        }
        public bool DeleteStudent(int id)
        {
            StudentRepository sr = new StudentRepository();
            return sr.Delete(id);
        }
        public bool UpdateStudent(StudentModels student)
        {
            StudentRepository sr = new StudentRepository();
            return sr.Update(student);
        }
    }
}
