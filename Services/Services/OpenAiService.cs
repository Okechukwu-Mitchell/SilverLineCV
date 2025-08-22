using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace Logic.Services
{
	public class OpenAiService
	{
		private readonly HttpClient _httpClient;
		private readonly IConfiguration _config;

		public OpenAiService(HttpClient httpClient, IConfiguration config)
		{
			_httpClient = httpClient;
			_config = config;
		}

		//public async Task<string> AnalyzeCvdd(string cvText)
		//{
		//	var prompt = $@"
		//		You are a professional CV consultant.
		//		Analyze this CV and:
		//		- Highlight grammar/spelling issues
		//		- Suggest impactful improvements
		//		- Point out missing sections
		//		- Rewrite key paragraphs for better effect

		//		CV:
		//		{cvText}
		//		";

		//	return await CallChatGpt(prompt);
		//}
		public async Task<string> AnalyzeCv(string cvText)
		{
			var prompt = $@"
				I want you to act as a professional CV reviewer and career coach.

				Here’s a candidate’s CV:
				---
				{cvText}
				---

				Give a professional analysis:
				- Overall impression
				- Strengths
				- Weaknesses
				- Suggestions to improve
				- Highlight grammar/spelling issues
				- Suggest impactful improvements
				- Point out missing sections
				- Rewrite key paragraphs for better effect
				Keep it professional, impactful and clear.";

			return await CallChatGpt(prompt);
		}

		public async Task<string> RewriteCv(string cvText)
		{
			var prompt = $@"
				You are an expert CV writer. Rewrite the following CV to be modern, professional, and impactful:

				---
				{cvText}
				---

				Ensure:
				- Clear structure
				- Strong action words
				- Good formatting
				- Remove typos or errors

				Return ONLY the new CV text.";

			return await CallChatGpt(prompt);
		}


		public async Task<string> GenerateCv(Core.Models.GenerateCvRequest request)
		{
			var prompt = $@"
				Generate a professional CV in a clean text format using this info:
				- Job Title: {request.TargetJobTitle}
				- Skills: {request.Skills}
				- Work Experience: {request.WorkExperience}
				- Education: {request.Education}

				Write it like a proper CV with sections like Profile, Skills, Experience, Education.
				";

			return await CallChatGpt(prompt);
		}

		private async Task<string> CallChatGpt(string prompt)
		{
			var request = new
			{
				model = "gpt-4o",
				temperature = 0.3,
				messages = new[]
				{
					new { role = "system", content = "You are an expert CV writer and career coach." },
					new { role = "user", content = prompt }
				}
			};

			var json = JsonConvert.SerializeObject(request);
			var content = new StringContent(json, Encoding.UTF8, "application/json");

			_httpClient.DefaultRequestHeaders.Authorization =
				new AuthenticationHeaderValue("Bearer", _config["OpenAI:ApiKey"]);

			var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
			var resultJson = await response.Content.ReadAsStringAsync();

			
			var obj = JsonConvert.DeserializeObject<dynamic>(resultJson);

			if (obj?.error != null)
			{
				var errorMsg = obj.error.message?.ToString() ?? "Unknown error from OpenAI";
				throw new Exception("OpenAI API Error: " + errorMsg);
			}

			if (obj?.choices == null || obj.choices.Count == 0)
			{
				throw new Exception("OpenAI API returned no choices.");
			}

			var message = obj.choices[0].message.content?.ToString();
			return message;

		}

		public async Task<List<string>> GetFieldSuggestionsAsync(string field, string input)
		{
			string prompt = field switch
			{
				"Skills" => $"List 6 relevant skills based on: {input}",
				"Projects" => $"Suggest a better description for project: {input}",
				"Certifications" => $"Suggest proper certification title like: {input}",
				"Achievements" => $"Improve this achievement line: {input}",
				"Languages" => $"List only languages names matching: {input}",
				"Hobbies" => $"Suggest hobby phrasing for: {input}",
				_ => $"Suggest a professional phrasing for: {input}"
			};

			// call your _httpClient to OpenAI
			var raw = await CallChatGpt(prompt);
			return raw.Split('\n').Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
		}

	}
}
