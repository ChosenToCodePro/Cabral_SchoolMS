using BasicStudentInfo.Repository;
using ProEditionFiles.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProEditionFiles.Repository
{
    public class StudentRepository : GenericRepository<StudentModels>
    {
        public StudentRepository()
        {

        }

        internal StudentModels GetbyId(int id)
        {
            throw new NotImplementedException();
        }
    }
}
