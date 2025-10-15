using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Seguro.Models.cadastro;
using System.Text.Json;

namespace Seguro.Controllers.cadastro
{
    [Route("api/[controller]")]
    [ApiController]
    public class LegislacaoController : ControllerBase
    {

        private readonly string _filePath = Path.Combine(Directory.GetCurrentDirectory(), "Db\\legislacao.json");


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


        [HttpPut("{id}")]
        public IActionResult UpdateItem(string id, [FromBody] Legislacao legislacao)
        {
            // 1. Carregar o conteúdo do JSON
            string jsonString = System.IO.File.ReadAllText(_filePath);
            var items = System.Text.Json.JsonSerializer.Deserialize<List<Legislacao>>(jsonString);

            // 2. Encontrar o item pelo ID
            var itemToUpdate = items.FirstOrDefault(item => item.Id == id);

            if (itemToUpdate == null)
            {
                return NotFound();
            }

            //Modificar os dados existentes com os novos dados            
            itemToUpdate.Id = legislacao.Id;
            itemToUpdate.Nome = legislacao.Nome;
            itemToUpdate.Ativo = legislacao.Ativo;
            itemToUpdate.RamoId = legislacao.RamoId;
            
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

        [HttpGet("ativos")]
        public async Task<ActionResult<List<Legislacao>>> GetAllAtivo()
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

        [HttpPut("{id}/status")]
        public IActionResult UpdateStatus(string id)
        {
            // 1. Carregar o conteúdo do JSON
            string jsonString = System.IO.File.ReadAllText(_filePath);
            var items = System.Text.Json.JsonSerializer.Deserialize<List<Legislacao>>(jsonString);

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
        public async Task<IActionResult> Add([FromBody] Legislacao legislacao)
        {
            if (legislacao == null)
            {
                return BadRequest("Dados do item inválidos.");
            }

            try
            {
                List<Legislacao> items = new();
                if (System.IO.File.Exists(_filePath))
                {
                    string jsonString = await System.IO.File.ReadAllTextAsync(_filePath);
                    items = System.Text.Json.JsonSerializer.Deserialize<List<Legislacao>>(jsonString) ?? new List<Legislacao>();
                }

                var itemId = 0;

                if (items.Count > 0)
                {
                    itemId = items.Count + 1;
                }
                else
                {
                    itemId = 1;
                }

                //ramo.Id = items.Count > 0 ? items.Max(i => i.Id) + 1 : "1";
                legislacao.Id = itemId.ToString();
                items.Add(legislacao);

                string updatedJsonString = System.Text.Json.JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
                await System.IO.File.WriteAllTextAsync(_filePath, updatedJsonString);

                return CreatedAtAction(nameof(GetById), new { id = legislacao.Id }, legislacao);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro ao adicionar item: {ex.Message}");
            }
        }

    }
}
