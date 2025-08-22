using Core.Models;
using DocumentFormat.OpenXml.Packaging;
using Logic.Services;
using Microsoft.AspNetCore.Mvc;

namespace SilverLineCV.Controllers
{
	public class CVController : Controller
	{
		private readonly OpenAiService _openAiService;
		private readonly CvFileParser _parser;
		public CVController(OpenAiService openAiService, CvFileParser parser)
		{
			_openAiService = openAiService;
			_parser = parser;
		}
		public async Task<IActionResult> Index()
		{
			string testCv = "Experienced software engineer with knowledge of C# and .NET.";

			var analysis = await _openAiService.AnalyzeCv(testCv);

			ViewBag.AiResponse = analysis;

			return View();
		}

		[HttpGet]
		public IActionResult UploadCv()
		{
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> UploadCv(IFormFile cvFile)
		{
			if (cvFile == null || cvFile.Length == 0)
			{
				ModelState.AddModelError("", "No file selected.");
				return View();
			}

			var ext = Path.GetExtension(cvFile.FileName).ToLower();

			if (ext != ".pdf" && ext != ".docx")
			{
				ModelState.AddModelError("", "Only PDF or DOCX files are allowed.");
				return View();
			}

			using var ms = new MemoryStream();
			await cvFile.CopyToAsync(ms);
			ms.Position = 0;

			var text = _parser.ExtractText(ms, ext);

			var result = new CvUploadResult
			{
				FileName = cvFile.FileName,
				TextContent = text
			};

			return View("UploadResult", result);
		}

		public IActionResult UploadResult(CvUploadResult result)
		{
			return View(result);
		}

		[HttpGet]
		public async Task<IActionResult> AnalyzeCv(string text, string originalFileName)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				return RedirectToAction("UploadCv");
			}

			var analysis = await _openAiService.AnalyzeCv(text);

			var model = new CvAnalysisResult
			{
				OriginalText = text,
				AiFeedback = analysis,
				OriginalFileName = originalFileName
			};

			return View(model);
		}

		[HttpGet]
		public async Task<IActionResult> RewriteCv(string text, string originalFileName)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				return RedirectToAction("UploadCv");
			}

			var rewritten = await _openAiService.RewriteCv(text);

			var model = new CvAnalysisResult
			{
				OriginalText = text,
				RewrittenCv = rewritten,
				OriginalFileName = originalFileName
			};

			return View(model);
		}
		[HttpGet]
		public IActionResult DownloadDocx(string cv, string fileName)
		{
			var ms = new MemoryStream();

			using (var wordDoc = WordprocessingDocument.Create(ms,
				DocumentFormat.OpenXml.WordprocessingDocumentType.Document, true))
			{
				var mainPart = wordDoc.AddMainDocumentPart();

				var body = new DocumentFormat.OpenXml.Wordprocessing.Body();

				foreach (var line in cv.Split('\n'))
				{
					var para = new DocumentFormat.OpenXml.Wordprocessing.Paragraph(
						new DocumentFormat.OpenXml.Wordprocessing.Run(
							new DocumentFormat.OpenXml.Wordprocessing.Text(line ?? string.Empty)
							{
								Space = DocumentFormat.OpenXml.SpaceProcessingModeValues.Preserve
							}));

					body.Append(para);
				}

				mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document(body);
			}

			ms.Position = 0;

			var finalFileName = $"{fileName}_RewrittenCV.docx";

			return File(ms,
				"application/vnd.openxmlformats-officedocument.wordprocessingml.document",
				finalFileName);
		}

		[HttpGet]
		public IActionResult DownloadPdf(string cv, string fileName)
		{
			using var ms = new MemoryStream();

			using (var doc = new PdfSharpCore.Pdf.PdfDocument())
			{
				var page = doc.AddPage();
				var gfx = PdfSharpCore.Drawing.XGraphics.FromPdfPage(page);
				var font = new PdfSharpCore.Drawing.XFont("Arial", 12);

				var lines = cv.Split('\n');
				double y = 40;
				foreach (var line in lines)
				{
					gfx.DrawString(line, font, PdfSharpCore.Drawing.XBrushes.Black, 20, y);
					y += 20;
				}

				doc.Save(ms);
			}

			var finalFileName = $"{fileName}_RewrittenCV.pdf";

			return File(ms.ToArray(), "application/pdf", finalFileName);
		}

		public IActionResult GenerateFromScratch()
		{
			return View();
		}

		//[HttpGet]
		//public async Task<IActionResult> GetSuggestions(string field, string input)
		// {
		//	if (string.IsNullOrEmpty(input)) return Ok(new string[0]);

		//	var suggestions = await _openAiService.GetFieldSuggestionsAsync(field, input);
		//	return Ok(suggestions ?? new List<string>());
			
		//}

		public class SuggestionRequest
		{
			public string? Field { get; set; }
			public string? Input { get; set; }
		}
		public class CVFormModel
		{
			public string FullName { get; set; }
			public string Email { get; set; }
			public string Phone { get; set; }
			public string Address { get; set; }
			public string LinkedIn { get; set; }
			public string Facebook { get; set; }
			public string X { get; set; }

			public List<string> Skills { get; set; }
			public List<string> Hobbies { get; set; }
			public List<string> Languages { get; set; }
			public List<string> Certifications { get; set; }
			public List<string> Projects { get; set; }
			public List<string> Awards { get; set; }
			public List<string> References { get; set; }

			public List<ExperienceModel> Experience { get; set; }
			public List<EducationModel> Education { get; set; }
		}

		public class ExperienceModel
		{
			public string Role { get; set; }
			public string Company { get; set; }
			public DateTime StartDate { get; set; }
			public DateTime? EndDate { get; set; }
			public bool IsCurrent { get; set; }
		}

		public class EducationModel
		{
			public string School { get; set; }
			public string Course { get; set; }
			public DateTime StartDate { get; set; }
			public DateTime? EndDate { get; set; }
			public bool IsOngoing { get; set; }
		}

		public class AISuggestionModel
		{
			public string Summary { get; set; }
			public List<string> Skills { get; set; }
		}

		public class GeneratedCVModel : CVFormModel
		{
			public string Summary { get; set; }
		}

	}
}
