namespace ZoomNet.Models
{
	/// <summary>Enumeration to indicate the type of license.</summary>
	public enum LicenseOption : long
	{
		/// <summary>Licensed.</summary>
		Licensed = 2,

		/// <summary>Zoom Workplace Enterprise.</summary>
		WorkplaceEnterprise = 4,

		/// <summary>Zoom Workplace Enterprise Plus.</summary>
		WorkplaceEnterprisePlus = 8,

		/// <summary>Zoom Workplace Enterprise Plus with US and Canada Unlimited.</summary>
		WorkplaceEnterprisePlusWithUsAndCanadaUnlimited = 16,

		/// <summary>Zoom Workplace Enterprise Plus with UK and Ireland Unlimited.</summary>
		WorkplaceEnterprisePlusWithUkAndIrelandUnlimited = 32,

		/// <summary>Zoom Workplace Enterprise Plus with Australia and New Zealand Unlimited.</summary>
		WorkplaceEnterprisePlusWithAustraliaAndNewZealandUnlimited = 64,

		/// <summary>Zoom Workplace Enterprise Plus with Japan Unlimited.</summary>
		WorkplaceEnterprisePlusWithJapanUnlimited = 128,

		/// <summary>Zoom Workplace Enterprise Plus with Global Select.</summary>
		WorkplaceEnterprisePlusWithGlobalSelect = 33554432,

		/// <summary>Zoom Workplace Enterprise Premier with US and Canada Unlimited.</summary>
		WorkplaceEnterprisePremierWithUsAndCanadaUnlimited = 134217728,

		/// <summary>Zoom Workplace Enterprise Premier with Australia and New Zealand Unlimited.</summary>
		WorkplaceEnterprisePremierWithAustraliaAndNewZealandUnlimited = 1073741824,

		/// <summary>Zoom Workplace Enterprise Premier with UK and Ireland Unlimited.</summary>
		WorkplaceEnterprisePremierWithUkAndIrelandUnlimited = 536870912,

		/// <summary>Zoom Workplace Enterprise Premier with Japan Unlimited.</summary>
		WorkplaceEnterprisePremierWithJapanUnlimited = 268435456,

		/// <summary>Zoom Workplace Enterprise Plus with US and Canada Unlimited.</summary>
		WorkplaceEnterpriseProPlusWithUsAndCanadaUnlimited = 4398046511104,

		/// <summary>Zoom Workplace for Education School and Campus Plus with US/CA Unlimited.</summary>
		ZoomWorkplaceForEducationSchoolAndCampusPlusWithUsAndCaUnlimited = 137438953472,

		/// <summary>Zoom Workplace for Education School and Campus Plus with AU/NZ Unlimited.</summary>
		ZoomWorkplaceForEducationSchoolAndCampusPlusWithAuAndNzUnlimited = 1099511627776,

		/// <summary>Zoom Workplace for Education School and Campus Plus with UK/IR Unlimited.</summary>
		ZoomWorkplaceForEducationSchoolAndCampusPlusWithUkAndIrUnlimited = 549755813888,

		/// <summary>Zoom Workplace for Education School and Campus Plus with Japan Unlimited.</summary>
		ZoomWorkplaceForEducationSchoolAndCampusPlusWithJapanUnlimited = 274877906944,

		/// <summary>Zoom Workplace for Education School and Campus Plus with Global Select.</summary>
		ZoomWorkplaceForEducationSchoolAndCampusPlusWithGlobalSelect = 2199023255552,

		/// <summary>Zoom Workplace for Education Enterprise Premier with US/CA Unlimited.</summary>
		ZoomWorkplaceForEducationEnterprisePremierWithUsAndCaUnlimited = 4294967296,

		/// <summary>Zoom Workplace for Education Enterprise Premier with AU/NZ Unlimited.</summary>
		ZoomWorkplaceForEducationEnterprisePremierWithAuAndNzUnlimited = 34359738368,

		/// <summary>Zoom Workplace for Education Enterprise Premier with UK/IR Unlimited.</summary>
		ZoomWorkplaceForEducationEnterprisePremierWithUkAndIrUnlimited = 17179869184,

		/// <summary>Zoom Workplace for Education Enterprise Premier with Japan Unlimited.</summary>
		ZoomWorkplaceForEducationEnterprisePremierWithJapanUnlimited = 8589934592,

		/// <summary>Zoom Workplace for Education Enterprise Premier with Global Select.</summary>
		ZoomWorkplaceForEducationEnterprisePremierWithGlobalSelect = 68719476736,
	}
}
