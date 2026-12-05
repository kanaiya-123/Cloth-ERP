// CLOTHERP - Centralized User Data Store
export const USER_STORAGE_KEYS = {
    USERS: 'clotherp_users_db'
};

const SEED_USERS = [
    {
        id: 'usr_admin_001',
        employeeId: 'EMP-2021-001',
        name: 'Suresh Singhania',
        username: 'admin',
        email: 'admin@clotherp.local',
        password: 'Admin@123',
        phone: '+91 98110 99887',
        role: 'Admin',
        department: 'Executive Administration',
        branch: 'Central Headquarters',
        status: 'Active',
        joinedDate: '2021-01-10',
        avatar: 'SS',
        bio: 'Principal ERP Administrator and Founder of ClothERP Apparel Operations.',
        createdAt: '2021-01-10T09:00:00Z',
        createdBy: 'System'
    },
    {
        id: 'usr_mgr_002',
        employeeId: 'EMP-2022-014',
        name: 'Rajesh Mehta',
        username: 'manager',
        email: 'manager@clotherp.local',
        password: 'Manager@123',
        phone: '+91 97230 45678',
        role: 'Manager',
        department: 'Store & Inventory Management',
        branch: 'Surat Flagship Hub',
        status: 'Active',
        joinedDate: '2022-06-01',
        avatar: 'RM',
        bio: 'Operations manager overseeing multi-counter billing, warehouse replenishment, and supplier logistics.',
        createdAt: '2022-06-01T09:00:00Z',
        createdBy: 'Admin'
    },
    {
        id: 'usr_sales_003',
        employeeId: 'EMP-2024-089',
        name: 'Priya Sharma',
        username: 'sales',
        email: 'sales@clotherp.local',
        password: 'Sales@123',
        phone: '+91 98765 43210',
        role: 'SalesStaff',
        department: 'Retail Counter Sales & Billing',
        branch: 'Retail Counter #01',
        status: 'Active',
        joinedDate: '2024-03-15',
        avatar: 'PS',
        bio: 'Senior retail sales executive specializing in ethnic sarees, designer lehengas, and fabric billing.',
        createdAt: '2024-03-15T09:00:00Z',
        createdBy: 'Admin'
    },
    {
        id: 'usr_purch_004',
        employeeId: 'EMP-2023-042',
        name: 'Amit Patel',
        username: 'purchase',
        email: 'purchase@clotherp.local',
        password: 'Purchase@123',
        phone: '+91 99040 12345',
        role: 'PurchaseStaff',
        department: 'Procurement & Warehouse Logistics',
        branch: 'Warehouse Logistics Hub',
        status: 'Active',
        joinedDate: '2023-08-20',
        avatar: 'AP',
        bio: 'Procurement specialist handling purchase orders, vendor negotiations, and fabric lot GRN inspections.',
        createdAt: '2023-08-20T09:00:00Z',
        createdBy: 'Admin'
    }
];

class UserStore {
    get(key) {
        try {
            const raw = localStorage.getItem(key);
            if (raw) return JSON.parse(raw);
            // Seed on first load
            if (key === USER_STORAGE_KEYS.USERS) {
                localStorage.setItem(key, JSON.stringify(SEED_USERS));
                return SEED_USERS;
            }
            return [];
        } catch {
            return [];
        }
    }

    set(key, data) {
        localStorage.setItem(key, JSON.stringify(data));
    }
}

export const userStore = new UserStore();
