using stock_dge.Models;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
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
    public class ItemController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public ItemController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public JsonResult Get()
        {
            string query = @"
                    select item.id, item.id_user,
                    users.name, item.name,
                    item.other,
                    item.qtd,
                    item.image
                    from item join users on users.id = item.id_user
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
        public ActionResult<Item> Get(int id)
        {
            string query = @"
                    select id, id_user, name,
                    qtd,
                    other, image
                    from item where id = @id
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

            Item li = new Item
            {
                id = Convert.ToInt32(table.Rows[0]["id"]),
                id_user = Convert.ToInt32(table.Rows[0]["id_user"]),
                name = table.Rows[0]["name"].ToString(),
                other = table.Rows[0]["other"].ToString(),
                qtd = Convert.ToInt32(table.Rows[0]["qtd"]),
                image = table.Rows[0]["image"].ToString(),
            };

            return Ok(li);

        }

        [HttpPost]
        public IActionResult Post(Item li)
        {
            string query = @"
                    insert into item (name, other, qtd, id_user, image) values
                    (@name, @other, @qtd, @id_user, @image);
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
                        myCommand.Parameters.AddWithValue("@name", li.name);
                        myCommand.Parameters.AddWithValue("@other", li.other);
                        myCommand.Parameters.AddWithValue("@id_user", li.id_user);
                        myCommand.Parameters.AddWithValue("@qtd", li.qtd);
                        myCommand.Parameters.AddWithValue("@image", li.image);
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
        public IActionResult Put(Item li)
        {
            string query = @"
                    update item set
                    other = @other,
                    id_user = @id_user,
                    qtd = @qtd,
                    image = @image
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
                        myCommand.Parameters.AddWithValue("@id", li.id);
                        myCommand.Parameters.AddWithValue("@name", li.name);
                        myCommand.Parameters.AddWithValue("@other", li.other);
                        myCommand.Parameters.AddWithValue("@id_user", li.id_user);
                        myCommand.Parameters.AddWithValue("@qtd", li.qtd);
                        myCommand.Parameters.AddWithValue("@image", li.image);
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
                    delete from item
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
