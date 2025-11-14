using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/* task 2
Generics tapşırığı

IRepository<T> adlı generic interface yarat. 
Metodları: Add, Remove, GetAll. Bundan istifadə edən InMemoryRepository<T> adlı sinif yaz. 
Student modeli yarat və Main-də repository üzərindən student obyektlərini əlavə et, sil və nəticəni GetAll ilə geri al.
*/
namespace classtask5
{
    public interface IRepository<T>
    {
        //T Get(int id);
        public void Add(T item); 
        public void Remove(T item); 
        public List<T> GetAll(); 
             
    }
}
