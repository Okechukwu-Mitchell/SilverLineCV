using DocumentFormat.OpenXml.Packaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UglyToad.PdfPig;

namespace Logic.Services
{
	public class CvFileParser
	{
		public string ExtractText(Stream fileStream, string fileExtension)
		{
			if (fileExtension == ".pdf")
			{
				return ExtractFromPdf(fileStream);
			}
			else if (fileExtension == ".docx")
			{
				return ExtractFromDocx(fileStream);
			}
			else
			{
				throw new Exception("Unsupported file type.");
			}
		}

		private string ExtractFromPdf(Stream stream)
		{
			var sb = new StringBuilder();
			using (var pdf = PdfDocument.Open(stream))
			{
				foreach (var page in pdf.GetPages())
				{
					sb.AppendLine(page.Text);
				}
			}
			return sb.ToString();
		}

		private string ExtractFromDocx(Stream stream)
		{
			using (var wordDoc = WordprocessingDocument.Open(stream, false))
			{
				var body = wordDoc.MainDocumentPart.Document.Body;
				return body?.InnerText ?? "";
			}
		}
	}
}
