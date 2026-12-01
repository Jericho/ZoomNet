namespace ZoomNet.Models
{
	/// <summary>Enumeration to indicate the united plan type.</summary>
	public enum UnitedPlanType
	{
		/// <summary>United Pro plan with unlimited calling to the United States and Canada.</summary>
		UnitedProWithUSAndCanadaUnlimited = 1,

		/// <summary>United Pro plan with unlimited access in the United Kingdom and Ireland.</summary>
		UnitedProWithUkAndIrelandUnlimited = 2,

		/// <summary>United Pro plan with unlimited access in Australia and New Zealand.</summary>
		UnitedProWithAuAndNzUnlimited = 4,

		/// <summary>United Pro plan with unlimited access in the United States, Canada, United Kingdom, Ireland, Australia and New Zealand.</summary>
		UnitedProWithGlobalSelect = 8,

		/// <summary>United Pro plan with Zoom Phone Pro.</summary>
		UnitedProWithZoomPhonePro = 16,

		/// <summary>United Business plan with unlimited calling to the United States and Canada.</summary>
		UnitedBizWithUSAndCanadaUnlimited = 32,

		/// <summary>United Business plan with unlimited access in the United Kingdom and Ireland.</summary>
		UnitedBizWithUkAndIrelandUnlimited = 64,

		/// <summary>United Business plan with unlimited access in Australia and New Zealand.</summary>
		UnitedBizWithAuAndNzUnlimited = 128,

		/// <summary>United Business plan with unlimited access in the United States, Canada, United Kingdom, Ireland, Australia and New Zealand.</summary>
		UnitedBizWithGlobalSelect = 256
	}
}
