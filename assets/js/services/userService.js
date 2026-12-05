// CLOTHERP - User Management Service (Admin Only - SQL Server Connected)
import { userStore, USER_STORAGE_KEYS } from './userStore.js';
import { authService } from './authService.js';
import { apiClient } from './apiClient.js';

const DYNAMIC_USERS_KEY = 'clotherp_dynamic_users';

class UserService {
    _delay() {
        return Promise.resolve();
    }

    // ─── Read all users (with filters) ───────────────────────────
    async getUsers({ page = 1, pageSize = 10, search = '', role = '', status = '' } = {}) {
        if (apiClient.getToken()) {
            try {
                const params = new URLSearchParams({ page, pageSize, search, role, status });
                const res = await apiClient.get(`/api/users?${params.toString()}`);
                const allRes = await apiClient.get('/api/users?page=1&pageSize=200');
                const all = allRes.items || res.items || [];
                const totalItems = res.total ?? res.totalCount ?? (res.items || []).length;
                return {
                    items: res.items || [],
                    summary: {
                        total: all.length,
                        managers: all.filter(u => u.role === 'Manager').length,
                        salesStaff: all.filter(u => u.role === 'SalesStaff').length,
                        purchaseStaff: all.filter(u => u.role === 'PurchaseStaff').length,
                        active: all.filter(u => u.status === 'Active').length,
                        inactive: all.filter(u => u.status === 'Inactive').length
                    },
                    pagination: { page, pageSize, totalItems, totalPages: Math.ceil(totalItems / pageSize) || 1 }
                };
            } catch (e) {
                console.warn('API getUsers fallback:', e.message);
            }
        }

        await this._delay();
        let items = userStore.get(USER_STORAGE_KEYS.USERS);

        if (search && search.trim()) {
            const q = search.trim().toLowerCase();
            items = items.filter(u =>
                (u.name && u.name.toLowerCase().includes(q)) ||
                (u.username && u.username.toLowerCase().includes(q)) ||
                (u.email && u.email.toLowerCase().includes(q)) ||
                (u.employeeId && u.employeeId.toLowerCase().includes(q)) ||
                (u.branch && u.branch.toLowerCase().includes(q)) ||
                (u.department && u.department.toLowerCase().includes(q))
            );
        }

        if (role) items = items.filter(u => u.role === role);
        if (status) items = items.filter(u => u.status === status);

        const totalItems = items.length;
        const totalPages = Math.ceil(totalItems / pageSize) || 1;
        const paginated = items.slice((page - 1) * pageSize, page * pageSize);

        const all = userStore.get(USER_STORAGE_KEYS.USERS);
        return {
            items: paginated,
            summary: {
                total: all.length,
                managers: all.filter(u => u.role === 'Manager').length,
                salesStaff: all.filter(u => u.role === 'SalesStaff').length,
                purchaseStaff: all.filter(u => u.role === 'PurchaseStaff').length,
                active: all.filter(u => u.status === 'Active').length,
                inactive: all.filter(u => u.status === 'Inactive').length
            },
            pagination: { page, pageSize, totalItems, totalPages }
        };
    }

    // ─── Get single user ─────────────────────────────────────────
    async getUserById(id) {
        if (apiClient.getToken() && !String(id).startsWith('usr_')) {
            try {
                const res = await apiClient.get(`/api/users/${id}`);
                if (res.success && res.data) return res.data;
            } catch (e) {
                console.warn('API getUserById fallback:', e.message);
            }
        }
        const items = userStore.get(USER_STORAGE_KEYS.USERS);
        return items.find(u => u.id === id) || null;
    }

    // ─── Create new user ─────────────────────────────────────────
    async createUser(data) {
        if (apiClient.getToken()) {
            try {
                const res = await apiClient.post('/api/users', {
                    name: data.name,
                    username: data.username,
                    email: data.email,
                    password: data.password,
                    phone: data.phone || '',
                    role: data.role,
                    department: data.department || this._defaultDept(data.role),
                    branch: data.branch || 'Central Headquarters',
                    joinedDate: data.joinedDate || new Date().toISOString().split('T')[0],
                    bio: data.bio || ''
                });
                return { success: res.success, user: res.data, message: res.message };
            } catch (e) {
                return { success: false, message: e.message };
            }
        }
        await this._delay(200);

        const items = userStore.get(USER_STORAGE_KEYS.USERS);

        // Validations
        if (!data.name || !data.username || !data.email || !data.password || !data.role) {
            return { success: false, message: 'Name, Username, Email, Password and Role are required.' };
        }
        if (!['Manager', 'SalesStaff', 'PurchaseStaff'].includes(data.role)) {
            return { success: false, message: 'Invalid role. Allowed: Manager, SalesStaff, PurchaseStaff.' };
        }

        const usernameExists = items.some(u => u.username.toLowerCase() === data.username.trim().toLowerCase());
        if (usernameExists) {
            return { success: false, message: `Username "${data.username}" is already taken.` };
        }

        const emailExists = items.some(u => u.email.toLowerCase() === data.email.trim().toLowerCase());
        if (emailExists) {
            return { success: false, message: `Email "${data.email}" is already registered.` };
        }

        if (data.password.length < 6) {
            return { success: false, message: 'Password must be at least 6 characters.' };
        }

        // Generate avatar initials
        const nameParts = data.name.trim().split(/\s+/);
        const avatar = nameParts.length > 1
            ? (nameParts[0][0] + nameParts[nameParts.length - 1][0]).toUpperCase()
            : data.name.slice(0, 2).toUpperCase();

        // Generate unique ID & employee ID
        const rolePrefix = data.role === 'Manager' ? 'mgr' : data.role === 'SalesStaff' ? 'sales' : 'purch';
        const ts = Date.now();
        const newUser = {
            id: `usr_${rolePrefix}_${ts}`,
            employeeId: `EMP-${new Date().getFullYear()}-${String(items.length + 1).padStart(3, '0')}`,
            name: data.name.trim(),
            username: data.username.trim().toLowerCase(),
            email: data.email.trim().toLowerCase(),
            password: data.password,
            phone: data.phone || '',
            role: data.role,
            department: data.department || this._defaultDept(data.role),
            branch: data.branch || 'Central Headquarters',
            status: 'Active',
            joinedDate: data.joinedDate || new Date().toISOString().split('T')[0],
            avatar,
            bio: data.bio || '',
            createdAt: new Date().toISOString(),
            createdBy: authService.getCurrentUser()?.name || 'Admin'
        };

        items.push(newUser);
        userStore.set(USER_STORAGE_KEYS.USERS, items);

        // Also register in authService dynamic registry so user can log in
        this._syncToAuthRegistry(newUser);

        return { success: true, user: newUser, message: `User "${newUser.name}" created successfully.` };
    }

    // ─── Update existing user ─────────────────────────────────────
    async updateUser(id, data) {
        if (apiClient.getToken() && !String(id).startsWith('usr_')) {
            try {
                const res = await apiClient.put(`/api/users/${id}`, data);
                return { success: res.success, user: res.data, message: res.message };
            } catch (e) {
                return { success: false, message: e.message };
            }
        }
        await this._delay(150);
        const items = userStore.get(USER_STORAGE_KEYS.USERS);
        const idx = items.findIndex(u => u.id === id);
        if (idx === -1) return { success: false, message: 'User not found.' };

        const existing = items[idx];

        // Check username uniqueness (excluding self)
        if (data.username && data.username.trim().toLowerCase() !== existing.username) {
            const taken = items.some((u, i) => i !== idx && u.username.toLowerCase() === data.username.trim().toLowerCase());
            if (taken) return { success: false, message: `Username "${data.username}" is already taken.` };
        }

        // Recalculate avatar if name changed
        let avatar = existing.avatar;
        if (data.name && data.name.trim() !== existing.name) {
            const nameParts = data.name.trim().split(/\s+/);
            avatar = nameParts.length > 1
                ? (nameParts[0][0] + nameParts[nameParts.length - 1][0]).toUpperCase()
                : data.name.slice(0, 2).toUpperCase();
        }

        const updated = {
            ...existing,
            ...data,
            id,
            avatar,
            updatedAt: new Date().toISOString(),
            updatedBy: authService.getCurrentUser()?.name || 'Admin'
        };

        items[idx] = updated;
        userStore.set(USER_STORAGE_KEYS.USERS, items);
        this._syncToAuthRegistry(updated);

        return { success: true, user: updated, message: `User "${updated.name}" updated successfully.` };
    }

    // ─── Toggle user status (Activate / Deactivate) ───────────────
    async toggleStatus(id) {
        if (apiClient.getToken() && !String(id).startsWith('usr_')) {
            try {
                const res = await apiClient.patch(`/api/users/${id}/toggle-status`);
                return { success: res.success, status: res.data, message: res.message };
            } catch (e) {
                return { success: false, message: e.message };
            }
        }
        const items = userStore.get(USER_STORAGE_KEYS.USERS);
        const idx = items.findIndex(u => u.id === id);
        if (idx === -1) return { success: false, message: 'User not found.' };

        // Protect admin
        if (items[idx].role === 'Admin') {
            return { success: false, message: 'Admin account cannot be deactivated.' };
        }

        items[idx].status = items[idx].status === 'Active' ? 'Inactive' : 'Active';
        items[idx].updatedAt = new Date().toISOString();
        userStore.set(USER_STORAGE_KEYS.USERS, items);

        return { success: true, status: items[idx].status, message: `User ${items[idx].status === 'Active' ? 'activated' : 'deactivated'} successfully.` };
    }

    // ─── Reset password ───────────────────────────────────────────
    async resetPassword(id, newPassword) {
        if (!newPassword || newPassword.length < 6) {
            return { success: false, message: 'Password must be at least 6 characters.' };
        }
        if (apiClient.getToken() && !String(id).startsWith('usr_')) {
            try {
                const res = await apiClient.patch(`/api/users/${id}/reset-password`, { newPassword });
                return { success: res.success, message: res.message };
            } catch (e) {
                return { success: false, message: e.message };
            }
        }
        const items = userStore.get(USER_STORAGE_KEYS.USERS);
        const idx = items.findIndex(u => u.id === id);
        if (idx === -1) return { success: false, message: 'User not found.' };

        items[idx].password = newPassword;
        items[idx].updatedAt = new Date().toISOString();
        userStore.set(USER_STORAGE_KEYS.USERS, items);
        this._syncToAuthRegistry(items[idx]);

        return { success: true, message: 'Password reset successfully.' };
    }

    // ─── Delete user ──────────────────────────────────────────────
    async deleteUser(id) {
        if (apiClient.getToken() && !String(id).startsWith('usr_')) {
            try {
                const res = await apiClient.delete(`/api/users/${id}`);
                return { success: res.success, message: res.message };
            } catch (e) {
                return { success: false, message: e.message };
            }
        }
        const items = userStore.get(USER_STORAGE_KEYS.USERS);
        const user = items.find(u => u.id === id);
        if (!user) return { success: false, message: 'User not found.' };
        if (user.role === 'Admin') return { success: false, message: 'Admin account cannot be deleted.' };

        const updated = items.filter(u => u.id !== id);
        userStore.set(USER_STORAGE_KEYS.USERS, updated);
        return { success: true, message: `User "${user.name}" deleted successfully.` };
    }

    // ─── Sync user into authService dynamic registry ──────────────
    _syncToAuthRegistry(user) {
        try {
            const registry = JSON.parse(localStorage.getItem(DYNAMIC_USERS_KEY) || '[]');
            const idx = registry.findIndex(u => u.id === user.id);
            const entry = {
                id: user.id,
                name: user.name,
                username: user.username,
                email: user.email,
                password: user.password,
                role: user.role,
                avatar: user.avatar,
                branch: user.branch,
                status: user.status
            };
            if (idx >= 0) registry[idx] = entry; else registry.push(entry);
            localStorage.setItem(DYNAMIC_USERS_KEY, JSON.stringify(registry));
        } catch (e) {
            console.error('Failed to sync user to auth registry', e);
        }
    }

    _defaultDept(role) {
        if (role === 'Manager') return 'Store & Inventory Management';
        if (role === 'SalesStaff') return 'Retail Counter Sales & Billing';
        if (role === 'PurchaseStaff') return 'Procurement & Warehouse Logistics';
        return 'General Operations';
    }
}

export const userService = new UserService();
