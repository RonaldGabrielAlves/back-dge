using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Relational;
using stock_dge.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace stock_dge.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SellController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public SellController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public JsonResult Get()
        {
            string query = @"
                    select sells.id, sells.id_user, sells.id_item, users.name as user_name, item.name as item_name, sells.qtd, sells.client, DATE_FORMAT(sells.date,'%d-%m-%Y')as date
                    from sells join users on users.id = sells.id_user JOIN item ON item.id = sells.id_item
            ";

            DataTable table = new DataTable();
            string sqlDataSource = _configuration.GetConnectionString("DGEAppCon");
            MySqlDataReader myReader;
            using (MySqlConnection mycon = new MySqlConnection(sqlDataSource))
            {
                mycon.Open();
                using (MySqlCommand myCommand = new MySqlCommand(query, mycon))
                {
                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader);

                    myReader.Close();
                    mycon.Close();
                }
            }

            return new JsonResult(table);

        }

        [HttpGet("{id}")]
        public ActionResult<SellID> Get(int id)
        {
            string query = @"
                    select sells.id, sells.id_user, sells.id_item, users.name as user_name, item.name as item_name, sells.qtd, sells.client, DATE_FORMAT(sells.date,'%d-%m-%Y')as date
                    from sells join users on users.id = sells.id_user JOIN item ON item.id = sells.id_item where id = @id
            ";

            DataTable table = new DataTable();
            string sqlDataSource = _configuration.GetConnectionString("DGEAppCon");
            MySqlDataReader myReader;
            using (MySqlConnection mycon = new MySqlConnection(sqlDataSource))
            {
                mycon.Open();
                using (MySqlCommand myCommand = new MySqlCommand(query, mycon))
                {
                    myCommand.Parameters.AddWithValue("@id", id);
                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader);

                    myReader.Close();
                    mycon.Close();
                }
            }

            SellID rli = new SellID
            {
                id = Convert.ToInt32(table.Rows[0]["id"]),
                id_user = Convert.ToInt32(table.Rows[0]["id_user"]),
                id_item = Convert.ToInt32(table.Rows[0]["id_item"]),
                item_name = table.Rows[0]["item_name"].ToString(),
                user_name = table.Rows[0]["user_name"].ToString(),
                qtd = Convert.ToInt32(table.Rows[0]["qtd"]),
                client = table.Rows[0]["client"].ToString(),
                date = table.Rows[0]["date"].ToString(),
            };

            return Ok(rli);

        }

        [HttpPost]
        public IActionResult Post(Sell rli)
        {
            string query = @"
                    insert into sells (id_user, id_item, qtd, client, date) values
                    (@id_user, @id_item, @qtd, @client, @date);
            ";

            DataTable table = new DataTable();
            string sqlDataSource = _configuration.GetConnectionString("DGEAppCon");
            MySqlDataReader myReader;
            using (MySqlConnection mycon = new MySqlConnection(sqlDataSource))
            {
                mycon.Open();
                using (MySqlCommand myCommand = new MySqlCommand(query, mycon))
                {
                    try
                    {
                        myCommand.Parameters.AddWithValue("@id_user", rli.id_user);
                        myCommand.Parameters.AddWithValue("@id_item", rli.id_item);
                        myCommand.Parameters.AddWithValue("@qtd", rli.qtd);
                        myCommand.Parameters.AddWithValue("@client", rli.client);
                        myCommand.Parameters.AddWithValue("@date", rli.date);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);

                        myReader.Close();
                        mycon.Close();
                        return new JsonResult("Adicionado com Sucesso!");
                    }
                    catch (MySql.Data.MySqlClient.MySqlException)
                    {
                        //return new JsonResult("Não foi possível adicionar.  Email já existente, tente com outro email!");
                        return StatusCode(400, "Não foi possível adicionar.");
                    }
                }
            }


        }

        [HttpPut]
        public IActionResult Put(Sell rli)
        {
            string query = @"
                    update sells set
                    id_user = @id_user,
                    id_item = @id_item,
                    qtd = @qtd,
                    client = @client,
                    date = @date
                    where id = @id;
            ";

            DataTable table = new DataTable();
            string sqlDataSource = _configuration.GetConnectionString("DGEAppCon");
            MySqlDataReader myReader;
            using (MySqlConnection mycon = new MySqlConnection(sqlDataSource))
            {
                mycon.Open();
                using (MySqlCommand myCommand = new MySqlCommand(query, mycon))
                {
                    try
                    {
                        myCommand.Parameters.AddWithValue("@id", rli.id);
                        myCommand.Parameters.AddWithValue("@id_user", rli.id_user);
                        myCommand.Parameters.AddWithValue("@id_item", rli.id_item);
                        myCommand.Parameters.AddWithValue("@qtd", rli.qtd);
                        myCommand.Parameters.AddWithValue("@client", rli.client);
                        myCommand.Parameters.AddWithValue("@date", rli.date);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);

                        myReader.Close();
                        mycon.Close();
                        return new JsonResult("Editado com Sucesso!");
                    }
                    catch (MySql.Data.MySqlClient.MySqlException)
                    {
                        //return new JsonResult("Não foi possível Editar.  Email já existente, tente com outro email!");
                        return StatusCode(400, "Não foi possível Editar.");
                    }
                }
            }


        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            string query = @"
                    delete from sells
                    where id =@id;
            ";

            DataTable table = new DataTable();
            string sqlDataSource = _configuration.GetConnectionString("DGEAppCon");
            MySqlDataReader myReader;
            using (MySqlConnection mycon = new MySqlConnection(sqlDataSource))
            {
                mycon.Open();
                using (MySqlCommand myCommand = new MySqlCommand(query, mycon))
                {
                    try
                    {
                        myCommand.Parameters.AddWithValue("@id", id);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);

                        myReader.Close();
                        mycon.Close();
                        return new JsonResult("Deletado com Sucesso!");
                    }
                    catch (MySql.Data.MySqlClient.MySqlException)
                    {
                        //return new JsonResult("Não foi possível deletar.  O cliente possui alugueis cadastrados!");
                        return StatusCode(400, "Não foi possível deletar.");
                    }
                }
            }


        }

    }
}
