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
        StudentRepository sr = new StudentRepository();
        public StudentModels GetStudentById(int id)
        {
            return sr.GetById(id);
        }
        public bool AddStudent(StudentModels student)
        {
            return sr.Add(student);
        }
        public bool DeleteStudent(int id)
        {
            return sr.Delete(id);
        }
    }
}
