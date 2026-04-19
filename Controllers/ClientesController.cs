using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace HamburgueriaApi.Controllers
{
    public class ClientesController : ApiController
    {

        private readonly Repositories.Cliente _repository;

        public ClientesController()
        {
            _repository = new Repositories.Cliente(Configurations.Config.GetConnection());
        }


        // GET: api/Clientes
        public async Task<IHttpActionResult> Get()
        {   
            try
            {
                return Ok(await _repository.GetAllAsync());
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        // GET: api/Clientes/5
        public string Get(int id)
        {
            return "value";
        }

        // POST: api/Clientes
        public async Task<IHttpActionResult> Post([FromBody] Models.Cliente cliente)
        {
            if (cliente is null)
                return BadRequest("Os dados do cliente não foram encaminhados corretamente!");
            
            try
            {
                await _repository.AddAsync(cliente);

                return Ok("Cliente cadastrado com sucesso!");

            }
            catch (Exception ex)
            {

                throw;
            }




        }

        // PUT: api/Clientes/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/Clientes/5
        public void Delete(int id)
        {
        }
    }
}
