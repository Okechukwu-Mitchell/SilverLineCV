using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
	public class GenerateCvRequest
	{
		public string? TargetJobTitle { get; set; }
		public string? Skills { get; set; }
		public string? WorkExperience { get; set; }
		public string? Education { get; set; }
	}
}
