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
        StudentRepository sr;
        public StudentModels GetStudentById(int id)
        {
            return sr.GetbyId(id);
            return sr.GetbyId(id);
        }
        public bool AddStudent(StudentModels student)
        {
            return sr.Add(student);
        }
        public bool DeleteStudent(int id)
        {
            return sr.Delete(id);
        }
        public bool UpdateStudent(StudentModels student)
        {
            return sr.Update(student);
        }
    }
}
