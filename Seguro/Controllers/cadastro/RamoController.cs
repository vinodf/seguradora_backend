using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Any;
using Newtonsoft.Json;
using Microsoft.AspNetCore.JsonPatch;
using Seguro.Models.cadastro;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Linq;

namespace Seguro.Controllers.cadastro
{
    [Route("api/[controller]")]
    [ApiController]
    public class RamoController : ControllerBase
    {
        private readonly string _filePath = Path.Combine(Directory.GetCurrentDirectory(), "Db\\ramo.json");

        
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                string jsonString = await System.IO.File.ReadAllTextAsync(_filePath);
                //Deserializa o JSON para um objeto C#
                var objetoJson = System.Text.Json.JsonSerializer.Deserialize<object>(jsonString);

                return Ok(objetoJson);
            }
            catch (FileNotFoundException)
            {
                return NotFound("Arquivo não encontrado.");
            }
            catch (System.Text.Json.JsonException)
            {
                return BadRequest("Erro ao deserializar o JSON.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetById(string id)
        {
            string campo = "Id";

            try
            {
                string jsonString = System.IO.File.ReadAllText(_filePath);
                var data = System.Text.Json.JsonSerializer.Deserialize<dynamic>(jsonString);
                
                if (data is JsonElement element && element.ValueKind == JsonValueKind.Array)
                {
                    var resultados = element.EnumerateArray()
                      .Where(item => item.TryGetProperty(campo, out JsonElement propriedade) && propriedade.GetString() == id)
                      .ToList();

                    if (resultados.Any())
                    {
                        return Ok(resultados);
                    }
                    else
                    {
                        return NotFound($"Nenhum registro encontrado com {campo} = {id}");
                    }
                }
                else if (data is JsonElement elementObject && elementObject.ValueKind == JsonValueKind.Object)
                {
                    if (elementObject.TryGetProperty(campo, out JsonElement propriedade) && propriedade.GetString() == id)
                    {
                        return Ok(elementObject);
                    }
                    else
                    {
                        return NotFound($"Nenhum registro encontrado com {campo} = {id}");
                    }
                }
                else
                {
                    return BadRequest("Formato de JSON inválido: array ou objeto esperado.");
                }


            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro ao processar o JSON: {ex.Message}");
            }
        }

        [HttpGet("ativos")]
        public async Task<ActionResult<List<Ramo>>> GetAllAtivo()
        {
            string campo = "Ativo";
            bool id = true;

            try
            {
                string jsonString = System.IO.File.ReadAllText(_filePath);
                var data = System.Text.Json.JsonSerializer.Deserialize<dynamic>(jsonString);

                if (data is JsonElement element && element.ValueKind == JsonValueKind.Array)
                {
                    var resultados = element.EnumerateArray()
                      .Where(item => item.TryGetProperty(campo, out JsonElement propriedade) && propriedade.GetBoolean() == id)
                      .ToList();

                    if (resultados.Any())
                    {
                        return Ok(resultados);
                    }
                    else
                    {
                        return NotFound($"Nenhum registro encontrado com {campo} = {id}");
                    }
                }
                else if (data is JsonElement elementObject && elementObject.ValueKind == JsonValueKind.Object)
                {
                    if (elementObject.TryGetProperty(campo, out JsonElement propriedade) && propriedade.GetBoolean() == id)
                    {
                        return Ok(elementObject);
                    }
                    else
                    {
                        return NotFound($"Nenhum registro encontrado com {campo} = {id}");
                    }
                }
                else
                {
                    return BadRequest("Formato de JSON inválido: array ou objeto esperado.");
                }


            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro ao processar o JSON: {ex.Message}");
            }
        }


        [HttpPut("{id}")]
        public IActionResult UpdateItem(string id, [FromBody] Ramo ramo)
        {
            // 1. Carregar o conteúdo do JSON
            string jsonString = System.IO.File.ReadAllText(_filePath);
            var items = System.Text.Json.JsonSerializer.Deserialize<List<Ramo>>(jsonString);
            
            // 2. Encontrar o item pelo ID
            var itemToUpdate = items.FirstOrDefault(item => item.Id == id);

            if (itemToUpdate == null)
            {
                return NotFound();
            }

            //Modificar os dados existentes com os novos dados            
            itemToUpdate.Id = ramo.Id;
            itemToUpdate.Nome = ramo.Nome;
            itemToUpdate.Ativo = ramo.Ativo;
            itemToUpdate.Codigoi4pro = ramo.Codigoi4pro;
            itemToUpdate.Codigoi4proProduto = ramo.Codigoi4proProduto;
            

            // 3. Aplicar as alterações usando JsonPatchDocument
            //patchDoc.ApplyTo(itemToUpdate);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // 4. Salvar as alterações de volta no JSON
            string updatedJsonString = System.Text.Json.JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
            System.IO.File.WriteAllText(_filePath, updatedJsonString);

            return Ok(itemToUpdate);
        }

        [HttpPut("{id}/status")]
        public IActionResult UpdateStatus(string id)
        {
            // 1. Carregar o conteúdo do JSON
            string jsonString = System.IO.File.ReadAllText(_filePath);
            var items = System.Text.Json.JsonSerializer.Deserialize<List<Ramo>>(jsonString);

            // 2. Encontrar o item pelo ID
            var itemToUpdate = items.FirstOrDefault(item => item.Id == id);

            if (itemToUpdate == null)
            {
                return NotFound();
            }

            // 3. Aplicar as alterações           
            itemToUpdate.Ativo = !itemToUpdate.Ativo;

            // 4. Salvar as alterações de volta no JSON
            string updatedJsonString = System.Text.Json.JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
            System.IO.File.WriteAllText(_filePath, updatedJsonString);

            return Ok(itemToUpdate);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Ramo ramo)
        {
            if (ramo == null)
            {
                return BadRequest("Dados do item inválidos.");
            }

            try
            {
                List<Ramo> items = new();
                if (System.IO.File.Exists(_filePath))
                {
                    string jsonString = await System.IO.File.ReadAllTextAsync(_filePath);
                    items = System.Text.Json.JsonSerializer.Deserialize<List<Ramo>>(jsonString) ?? new List<Ramo>();
                }

                var itemId = 0;

                if(items.Count > 0)
                {
                    itemId = items.Count + 1;
                } else
                {
                    itemId = 1;
                }

                //ramo.Id = items.Count > 0 ? items.Max(i => i.Id) + 1 : "1";
                ramo.Id = itemId.ToString();
                items.Add(ramo);

                string updatedJsonString = System.Text.Json.JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
                await System.IO.File.WriteAllTextAsync(_filePath, updatedJsonString);

                return CreatedAtAction(nameof(GetById), new { id = ramo.Id }, ramo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro ao adicionar item: {ex.Message}");
            }
        }

    }   


}
