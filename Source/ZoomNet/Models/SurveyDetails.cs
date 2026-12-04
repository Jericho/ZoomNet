using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Survey details.</summary>
	public class SurveyDetails
	{
		/// <summary>Gets or sets a value indicating whether to allow participants to anonymously answer survey questions.</summary>
		[JsonPropertyName("anonymous")]
		public bool AllowAnonymous { get; set; }

		/// <summary>Gets or sets the survey feedback.</summary>
		/// <remarks>This value defaults to Thank you so much for taking the time to complete the survey, your feedback really makes a difference.</remarks>
		[JsonPropertyName("feedback")]
		public string Feedback { get; set; }

		/// <summary>Gets or sets a value indicating whether to display the number in the questions name.</summary>
		[JsonPropertyName("numbered_questions")]
		public bool QuestionsAreNumbered { get; set; }

		/// <summary>Gets or sets the survey questions.</summary>
		[JsonPropertyName("questions")]
		public SurveyQuestion[] Questions { get; set; }

		/// <summary>Gets or sets a value indicating whether to display the question type.</summary>
		[JsonPropertyName("show_question_type")]
		public bool ShowQuestionType { get; set; }

		/// <summary>Gets or sets the survey title.</summary>
		[JsonPropertyName("title")]
		public string Title { get; set; }
	}
}
