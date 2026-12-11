using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PractWork10
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        // GET: api/<ValuesController>
        [HttpGet]
        public IEnumerable<string> Get(string task)
        {
            return new string[] { task };//добавление задач(?)
        }

        // GET api/<ValuesController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ValuesController>
        [HttpPost]
        public void Post([FromBody] string task)
        {
            Console.WriteLine(task); //получение всех задач(?)
        }

        // PUT api/<ValuesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string task)
        { 
        //реализовать связь между task и id. А как? Мб нужно бд создать для этого. Или список
            //получение задачи по id(?)
        }

        // DELETE api/<ValuesController>/5
        [HttpDelete("{id}")]
        public void Delete(int? task)
        {
            if (task != null)
                Delete(task);//удаление задач(?)
        }

    }
}

