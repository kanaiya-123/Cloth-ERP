// CLOTHERP - Centralized Company & Branch Master Settings Service
// Manages dynamic company details, logo, GST credentials, and print configurations

const COMPANY_SETTINGS_KEY = 'clotherp_company_settings';

const DEFAULT_COMPANY_SETTINGS = {
    companyName: 'CLOTHERP Apparel Industries Pvt. Ltd.',
    brandName: 'CLOTHERP',
    tagline: 'Clothing Business ERP',
    logoUrl: './assets/images/clotherp-logo.svg',
    address: 'Plot 104-108, GIDC Apparel Park, Khokhra',
    city: 'Ahmedabad',
    state: 'Gujarat',
    stateCode: '24',
    country: 'India',
    pincode: '380008',
    mobile: '+91 79 4899 2200',
    email: 'billing@clotherp.local',
    website: 'www.clotherp.local',
    gstin: '24AABCC1234F1Z5',
    pan: 'AABCC1234F',
    cin: 'U18101GJ2020PTC115482',
    bankDetails: {
        bankName: 'Bank of Baroda',
        accountName: 'KANAIYABHAI PRAHLADBHAI KHATRI',
        accountNumber: '03210100041908',
        ifscCode: 'BARB0ASARWA',
        branch: 'Asarwa, Ahmedabad (Bethak, Asarwa Chakla, Gujarat)',
        micrCode: '380012004',
        branchPhone: '079-22136713 / 78341',
        upiId: 'clotherp@barodampay'
    },
    termsInvoice: [
        'Goods once sold will be subject to company return policy.',
        'Payment should be made as per agreed terms.',
        'Warranty/return conditions apply according to product policy.',
        'All disputes are subject to the applicable jurisdiction.'
    ],
    termsEstimate: [
        'This estimate is valid until the mentioned validity date.',
        'Prices are subject to change after validity.',
        'GST will be charged as applicable.',
        'Final invoice may vary based on actual quantity/product selection.',
        'This document is an estimate and not a tax invoice.'
    ]
};

class CompanySettingsService {
    constructor() {
        this.settings = this._loadSettings();
    }

    _loadSettings() {
        try {
            const raw = localStorage.getItem(COMPANY_SETTINGS_KEY);
            if (raw) {
                const parsed = JSON.parse(raw);
                const merged = {
                    ...DEFAULT_COMPANY_SETTINGS,
                    ...parsed,
                    bankDetails: {
                        ...DEFAULT_COMPANY_SETTINGS.bankDetails,
                        ...(parsed.bankDetails || {})
                    }
                };
                if (parsed.bankDetails && parsed.bankDetails.accountNumber === '50200088991122') {
                    merged.bankDetails = { ...DEFAULT_COMPANY_SETTINGS.bankDetails };
                    localStorage.setItem(COMPANY_SETTINGS_KEY, JSON.stringify(merged));
                }
                return merged;
            }
        } catch (e) {
            console.error('Error loading company settings:', e);
        }
        return { ...DEFAULT_COMPANY_SETTINGS, bankDetails: { ...DEFAULT_COMPANY_SETTINGS.bankDetails } };
    }

    getSettings() {
        if (!this.settings) {
            this.settings = this._loadSettings();
        }
        return this.settings;
    }

    updateSettings(newSettings) {
        const current = this.getSettings();
        this.settings = {
            ...current,
            ...newSettings,
            bankDetails: {
                ...(current.bankDetails || DEFAULT_COMPANY_SETTINGS.bankDetails),
                ...(newSettings.bankDetails || {})
            }
        };
        try {
            localStorage.setItem(COMPANY_SETTINGS_KEY, JSON.stringify(this.settings));
        } catch (e) {
            console.error('Error saving company settings:', e);
        }
        return this.settings;
    }

    getFinancialYear(dateInput) {
        const d = dateInput ? new Date(dateInput) : new Date();
        const year = d.getFullYear();
        const month = d.getMonth() + 1; // 1-12
        if (month >= 4) {
            // April onwards -> FY year - (year+1)
            return `FY ${year}-${(year + 1).toString().slice(-2)}`;
        } else {
            // Jan to March -> FY (year-1) - year
            return `FY ${year - 1}-${year.toString().slice(-2)}`;
        }
    }
}

export const companySettingsService = new CompanySettingsService();
