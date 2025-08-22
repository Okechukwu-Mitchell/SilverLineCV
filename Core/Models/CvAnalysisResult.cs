using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
	public class CvAnalysisResult
	{
		public string? OriginalText { get; set; }
		public string? AiFeedback { get; set; }
		public string? RewrittenCv { get; set; }
		public string? OriginalFileName { get; set; }
	}
}
