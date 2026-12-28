using Microsoft.AspNetCore.Mvc;
using System.Reflection.PortableExecutable;
using ExcelDataReader;
using InteriorFinishAPI.Models;
using System.Net.Mime;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using System.Web;
using System.Net;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.Formatters;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;

namespace InteriorFinishAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduleController(IJobsRepository jobsRepository) : ControllerBase
    {
        [HttpGet]
        [Produces(MediaTypeNames.Application.Json)]
        public IActionResult Get()
        {
            string result = string.Empty;
            foreach (var source in Room.CalculateResources(jobsRepository))
            {
                result += $"{JsonConvert.SerializeObject(source)}\n";
                
            }
            return new ObjectResult(result);
        }
        [HttpGet]
        [Route("download")]
        public IActionResult GetExcel()
        {
            var fileName = $"test.xlsx";
            var mimeType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            XSSFWorkbook wb = new XSSFWorkbook();
            ISheet sheet = wb.CreateSheet();
            var titles = sheet.CreateRow(0);
            titles.CreateCell(0).SetCellValue("Позиция");
            titles.CreateCell(1).SetCellValue("Кол-во");
            titles.CreateCell(2).SetCellValue("Ед. изм.");
            titles.CreateCell(3).SetCellValue("Цена");
            int row_index = 1;
            decimal total = 0;
            foreach (var source in Room.CalculateResources(jobsRepository))
            {
                total += source._price;
                var record = sheet.CreateRow(row_index);
                record.CreateCell(0).SetCellValue(source._name);
                record.CreateCell(1).SetCellValue(source._quan.ToString());
                record.CreateCell(2).SetCellValue(source._unit.ToString());
                record.CreateCell(3).SetCellValue(source._price.ToString());
                row_index++;
            }
            sheet.CreateRow(row_index).CreateCell(3).SetCellValue(total.ToString());

            using var memoryStream = new MemoryStream();
            wb.Write(memoryStream);
            var fileBytes = memoryStream.ToArray();
            return File(fileBytes, mimeType, fileName);
        }
        [HttpPost]
        [Route("upload")]
        [Consumes(MediaTypeNames.Multipart.FormData)]
        public IActionResult ImportData(IFormFile input)
        {
            if (input == null) return BadRequest();
            Room.Clear();
            var stream = input.OpenReadStream();
            Console.WriteLine("Stream Opened");
            using (var reader = ExcelReaderFactory.CreateReader(stream))
            {
                var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                {
                    UseColumnDataType = false,
                    FilterSheet = (tableReader, sheetIndex) => sheetIndex < 2,
                    ConfigureDataTable = (tableReader) => new ExcelDataTableConfiguration()
                    {
                        EmptyColumnNamePrefix = "Column",
                        UseHeaderRow = true,
                        ReadHeaderRow = (rowReader) =>
                        {
                            rowReader.Read();
                        },
                        FilterRow = (rowReader) =>
                        {
                            return true;
                        },
                        FilterColumn = (rowReader, columnIndex) =>
                        {
                            return true;
                        }
                    }
                });

                var finLayers_sheet = result.Tables[0];
                var openings_sheet = result.Tables[1];
                Dictionary<string, Material> all_materials = new Dictionary<string, Material>();
                for (int index = 1; index < finLayers_sheet.Rows.Count; index++)
                {
                    Console.WriteLine($"Row {index}");
                    var row = finLayers_sheet.Rows[index];
                    string elmnt_name = row[1].ToString();
                    var mat1 = new Material(row[2].ToString());
                    var mat2 = new Material(row[3].ToString());
                    if (!all_materials.ContainsKey(row[2].ToString())) all_materials.Add(row[2].ToString(), mat1);
                    else all_materials.TryGetValue(row[2].ToString(), out mat1);
                    if (!all_materials.ContainsKey(row[3].ToString())) all_materials.Add(row[3].ToString(), mat2);
                    else all_materials.TryGetValue(row[3].ToString(), out mat2);
                    switch (elmnt_name)
                    {
                        case "Стена":
                            var wall = new Wall(Convert.ToInt16(row[0]), mat1, mat2, (Convert.ToDecimal(row[4])), (Convert.ToDecimal(row[5])), (Convert.ToDecimal(row[6])));
                            Room.Add(wall);
                            break;
                        case "Пол":
                            var floor = new Slab("Пол", mat1, mat2, (Convert.ToDecimal(row[7])));
                            Room.Add(floor);
                            break;
                        case "Потолок":
                            var ceiling = new Slab("Потолок", mat1, mat2, (Convert.ToDecimal(row[7])));
                            Room.Add(ceiling);
                            break;
                        default:
                            break;
                    }
                }
                for (int index = 1; index < openings_sheet.Rows.Count; index++)
                {
                    var row = openings_sheet.Rows[index];
                    var base_wall = Room.Find(Convert.ToInt16(row[0]));
                    if (base_wall != null)
                    {
                        var opening = new Opening(base_wall, (Convert.ToDecimal(row[1])), (Convert.ToDecimal(row[2])));
                        Room.Add(opening);
                    }
                }
            }


            return Created();
        }
        [HttpPost]
        public IActionResult Calculate([FromBody] List<ElementRequest> elements)
        {
            Room.Clear();

            foreach (var el in elements)
            {
                var firstMat = new Material(el.FirstLayer);
                var finishMat = new Material(el.FinishLayer);

                if (el.ElementType == "Wall")
                {
                    var wall = new Wall(0, firstMat, finishMat, el.Length, el.HeightMin, el.HeightMax);
                    Room.Add(wall);
                }
                else if (el.ElementType == "Slab-Floor")
                {
                    var slab = new Slab("Пол", firstMat, finishMat, el.Area);
                    Room.Add(slab);
                }
                else if (el.ElementType == "Slab-Ceiling")
                {
                    var slab = new Slab("Потолок", firstMat, finishMat, el.Area);
                    Room.Add(slab);
                }
            }

            return Created();
        }

        

    }
    public class ElementRequest
    {
        public string ElementType { get; set; }
        public decimal Length { get; set; }
        public decimal HeightMin { get; set; }
        public decimal HeightMax { get; set; }
        public decimal Area { get; set; }
        public string FirstLayer { get; set; }
        public string FinishLayer { get; set; }
    }
}
