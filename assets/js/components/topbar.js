// CLOTHERP - ERP Topbar Component with Integrated Light/Dark Theme Switcher
import { initNotifications } from './notifications.js?v=3.9';
import { initProfileMenu } from './profileMenu.js?v=3.9';
import { openMobileDrawer } from './sidebar.js';
import { authService } from '../services/authService.js';
import { openRoleSwitcherModal } from './roleSwitcher.js';
import { initTheme, toggleTheme, getCurrentTheme } from '../utils/theme.js';

export function initTopbar(containerId = 'topbarMount') {
    const container = document.getElementById(containerId);
    if (!container) return;

    // Ensure theme is initialized
    initTheme();

    // Format current date nicely
    const today = new Date();
    const dateFormatted = today.toLocaleDateString('en-GB', {
        day: '2-digit',
        month: 'short',
        year: 'numeric'
    });

    // Resolve breadcrumb dynamically
    const path = window.location.pathname.toLowerCase();
    let pageLabel = 'Dashboard';
    let pageIcon = 'layout-dashboard';

    if (path.includes('sales.html')) { pageLabel = 'Sales Orders & Billing'; pageIcon = 'shopping-cart'; }
    else if (path.includes('sale-details.html')) { pageLabel = 'Sale Details & Invoice'; pageIcon = 'file-text'; }
    else if (path.includes('purchases.html')) { pageLabel = 'Purchase Orders'; pageIcon = 'shopping-bag'; }
    else if (path.includes('purchase-details.html')) { pageLabel = 'Purchase Details & PO'; pageIcon = 'receipt'; }
    else if (path.includes('receive-purchase.html')) { pageLabel = 'Receive Goods (GRN)'; pageIcon = 'truck'; }
    else if (path.includes('estimates.html')) { pageLabel = 'Estimates & Quotations'; pageIcon = 'file-spreadsheet'; }
    else if (path.includes('profile.html')) { pageLabel = 'My Profile & Settings'; pageIcon = 'user'; }
    else if (path.includes('inventory.html')) { pageLabel = 'Inventory Stock'; pageIcon = 'boxes'; }
    else if (path.includes('suppliers.html')) { pageLabel = 'Suppliers Master'; pageIcon = 'building-2'; }
    else if (path.includes('customers.html')) { pageLabel = 'Customers Master'; pageIcon = 'users'; }
    else if (path.includes('products.html')) { pageLabel = 'Products Master'; pageIcon = 'tag'; }
    else if (path.includes('reports.html')) { pageLabel = 'Reports Hub'; pageIcon = 'bar-chart-3'; }
    else if (path.includes('purchase-returns.html')) { pageLabel = 'Purchase Returns'; pageIcon = 'corner-up-left'; }
    else if (path.includes('colors.html')) { pageLabel = 'Colors Master'; pageIcon = 'palette'; }
    else if (path.includes('sizes.html')) { pageLabel = 'Sizes Master'; pageIcon = 'ruler'; }
    else if (path.includes('categories.html')) { pageLabel = 'Categories'; pageIcon = 'folder-tree'; }
    else if (path.includes('brands.html')) { pageLabel = 'Brands'; pageIcon = 'award'; }
    else if (path.includes('users.html')) { pageLabel = 'User & Staff Management'; pageIcon = 'users'; }
    else if (path.includes('branches.html')) { pageLabel = 'Branches Master'; pageIcon = 'git-branch'; }
    else if (path.includes('warehouses.html')) { pageLabel = 'Warehouses'; pageIcon = 'warehouse'; }
    else if (path.includes('system-logs.html')) { pageLabel = 'System Logs'; pageIcon = 'terminal'; }
    else if (path.includes('notifications.html')) { pageLabel = 'Notification Center'; pageIcon = 'bell'; }
    else if (path.includes('journal-entries.html')) { pageLabel = 'Journal Entries'; pageIcon = 'book-open'; }
    else if (path.includes('chart-of-accounts.html')) { pageLabel = 'Chart of Accounts'; pageIcon = 'list-tree'; }

    const isDark = getCurrentTheme() === 'dark';
    const initialTooltip = isDark ? 'Switch to Light Mode' : 'Switch to Dark Mode';

    container.innerHTML = `
        <div class="topbar-container h-16 px-4 sm:px-6 lg:px-8 border-b border-slate-800/80 bg-slate-950/80 backdrop-blur-xl flex items-center justify-between sticky top-0 z-20">
            
            <!-- Left: Mobile Toggle & Breadcrumb -->
            <div class="flex items-center space-x-3 sm:space-x-4">
                <!-- Mobile Hamburger Button -->
                <button id="topbarMobileMenuBtn" class="p-2 rounded-xl bg-slate-900 border border-slate-800 text-slate-300 hover:text-white lg:hidden transition focus:outline-none" aria-label="Open navigation menu">
                    <i data-lucide="menu" class="w-5 h-5"></i>
                </button>

                <!-- Breadcrumb -->
                <div class="flex items-center space-x-2 text-xs">
                    <span class="text-slate-500 font-mono hidden sm:inline">Store Hub</span>
                    <span class="text-slate-400 hidden sm:inline">/</span>
                    <span class="font-bold flex items-center space-x-1.5">
                        <i data-lucide="${pageIcon}" class="w-3.5 h-3.5 text-blue-500"></i>
                        <span class="topbar-page-label">${pageLabel}</span>
                    </span>
                </div>
            </div>

            <!-- Center: Search Area Placeholder -->
            <div class="hidden md:flex items-center flex-1 max-w-md mx-6">
                <div class="relative w-full">
                    <div class="absolute inset-y-0 left-0 pl-3.5 flex items-center pointer-events-none text-slate-400">
                        <i data-lucide="search" class="w-4 h-4"></i>
                    </div>
                    <input 
                        type="text" 
                        id="globalSearchInput" 
                        placeholder="Search products, invoices, customers... (Ctrl + K)" 
                        class="w-full pl-10 pr-4 py-1.5 bg-slate-900/90 border border-slate-800 rounded-xl text-xs placeholder-slate-400 focus:outline-none focus:ring-2 focus:ring-blue-500/40 focus:border-blue-500 transition"
                    >
                </div>
            </div>

            <!-- Right: Date, Role, Refresh, Reload, Theme Toggle, Notifications & Profile Menu -->
            <div class="flex items-center space-x-1.5 sm:space-x-3">
                <!-- Live Date Badge -->
                <div class="hidden sm:flex items-center space-x-1.5 px-3 py-1.5 rounded-xl bg-slate-900/60 border border-slate-800/80 text-[11px] font-mono text-slate-400">
                    <i data-lucide="calendar" class="w-3.5 h-3.5 text-slate-500"></i>
                    <span>${dateFormatted}</span>
                </div>

                <!-- Role Switcher Quick Button -->
                <button id="btnTopbarRoleSwitcher" type="button" class="flex items-center space-x-1 sm:space-x-1.5 px-2 sm:px-2.5 py-1.5 rounded-xl bg-blue-600/15 hover:bg-blue-600/25 border border-blue-500/30 text-blue-500 text-[11px] font-semibold transition flex-shrink-0" title="Switch Role (Admin, Manager, Sales, Purchase)">
                    <i data-lucide="shield" class="w-3.5 h-3.5 text-blue-500"></i>
                    <span class="hidden sm:inline">Role:</span>
                    <span id="topbarCurrentRoleText" class="font-bold">Role</span>
                </button>

                <!-- REFRESH DATA BUTTON -->
                <button 
                    id="btnTopbarRefresh" 
                    type="button" 
                    class="p-1.5 sm:p-2 rounded-xl bg-slate-900 border border-slate-800 hover:border-slate-700 hover:bg-slate-850 text-slate-300 hover:text-white transition focus:outline-none focus:ring-2 focus:ring-blue-500/40 flex items-center justify-center w-8 h-8 sm:w-9 sm:h-9 flex-shrink-0 disabled:opacity-50 disabled:cursor-not-allowed" 
                    aria-label="Refresh Page Data"
                    title="Refresh Current Page Data"
                >
                    <i data-lucide="refresh-cw" id="topbarRefreshIcon" class="w-3.5 h-3.5 sm:w-4 sm:h-4"></i>
                </button>

                <!-- RELOAD PAGE BUTTON -->
                <button 
                    id="btnTopbarReload" 
                    type="button" 
                    class="p-1.5 sm:p-2 rounded-xl bg-slate-900 border border-slate-800 hover:border-slate-700 hover:bg-slate-850 text-slate-300 hover:text-white transition focus:outline-none focus:ring-2 focus:ring-blue-500/40 flex items-center justify-center w-8 h-8 sm:w-9 sm:h-9 flex-shrink-0 disabled:opacity-50 disabled:cursor-not-allowed" 
                    aria-label="Reload Current Page"
                    title="Reload Current Page"
                >
                    <i data-lucide="rotate-cw" id="topbarReloadIcon" class="w-3.5 h-3.5 sm:w-4 sm:h-4"></i>
                </button>

                <!-- THEME TOGGLE BUTTON -->
                <button 
                    id="btnThemeToggle" 
                    type="button" 
                    class="p-1.5 sm:p-2 rounded-xl bg-slate-900 border border-slate-800 hover:border-slate-700 hover:bg-slate-850 text-slate-300 hover:text-white transition focus:outline-none focus:ring-2 focus:ring-blue-500/40 flex items-center justify-center w-8 h-8 sm:w-9 sm:h-9 flex-shrink-0" 
                    aria-label="${initialTooltip}"
                    title="${initialTooltip}"
                >
                    <span id="themeToggleIconMount" class="flex items-center justify-center">
                        <i data-lucide="${isDark ? 'moon' : 'sun'}" class="w-4 h-4 ${isDark ? 'text-white' : 'text-amber-500'}"></i>
                    </span>
                </button>

                <!-- Notifications Mount -->
                <div id="topbarNotifMount"></div>

                <!-- Profile Menu Mount -->
                <div id="topbarProfileMount"></div>
            </div>

        </div>
    `;

    if (window.lucide) lucide.createIcons();

    // Mount subcomponents
    initNotifications('topbarNotifMount');
    initProfileMenu('topbarProfileMount');

    // Populate current role and bind switcher
    const currentUser = authService.getCurrentUser();
    const roleTextEl = document.getElementById('topbarCurrentRoleText');
    if (roleTextEl && currentUser) {
        roleTextEl.innerText = currentUser.role || 'Admin';
    }

    const roleBtn = document.getElementById('btnTopbarRoleSwitcher');
    if (roleBtn) {
        roleBtn.addEventListener('click', openRoleSwitcherModal);
    }

    // Attach Mobile Drawer Opener
    const mobileBtn = document.getElementById('topbarMobileMenuBtn');
    if (mobileBtn) {
        mobileBtn.addEventListener('click', openMobileDrawer);
    }

    // Attach Refresh Current Page Data Button (in-place when handler registered, else safe current-page refresh)
    const refreshBtn = document.getElementById('btnTopbarRefresh');
    if (refreshBtn) {
        refreshBtn.addEventListener('click', async (e) => {
            e.preventDefault();
            e.stopPropagation();
            if (refreshBtn.disabled || refreshBtn.dataset.loading === 'true') return;

            refreshBtn.dataset.loading = 'true';
            refreshBtn.disabled = true;
            const icon = document.getElementById('topbarRefreshIcon');
            if (icon) icon.classList.add('animate-spin');

            try {
                if (typeof window.__clotherpRefresh === 'function') {
                    await window.__clotherpRefresh();
                    showTopbarToast('Page data refreshed.', 'success');
                } else {
                    const ev = new CustomEvent('clotherp:refresh', { cancelable: true, detail: { handled: false } });
                    window.dispatchEvent(ev);
                    if (ev.detail.handled && ev.detail.promise) {
                        await ev.detail.promise;
                        showTopbarToast('Page data refreshed.', 'success');
                    } else {
                        // Trigger existing page reload without changing URL/route
                        window.location.reload();
                        return;
                    }
                }
            } catch (err) {
                console.error('Refresh failed:', err);
                showTopbarToast('Failed to refresh data.', 'error');
            } finally {
                refreshBtn.dataset.loading = 'false';
                refreshBtn.disabled = false;
                if (icon) icon.classList.remove('animate-spin');
            }
        });
    }

    // Attach Reload Current Page Button (reloads active page only, never redirects)
    const reloadBtn = document.getElementById('btnTopbarReload');
    if (reloadBtn) {
        reloadBtn.addEventListener('click', (e) => {
            e.preventDefault();
            e.stopPropagation();
            if (reloadBtn.disabled || reloadBtn.dataset.loading === 'true') return;

            reloadBtn.dataset.loading = 'true';
            reloadBtn.disabled = true;
            const icon = document.getElementById('topbarReloadIcon');
            if (icon) icon.classList.add('animate-spin');
            window.location.reload();
        });
    }

    // Attach Theme Toggle Logic
    const themeBtn = document.getElementById('btnThemeToggle');
    const iconMount = document.getElementById('themeToggleIconMount');
    if (themeBtn) {
        const updateToggleUI = () => {
            const activeTheme = getCurrentTheme();
            const isDarkMode = activeTheme === 'dark';
            const tip = isDarkMode ? 'Switch to Light Mode' : 'Switch to Dark Mode';
            themeBtn.setAttribute('title', tip);
            themeBtn.setAttribute('aria-label', tip);
            if (iconMount) {
                iconMount.innerHTML = isDarkMode 
                    ? `<i data-lucide="moon" class="w-4 h-4 text-white"></i>`
                    : `<i data-lucide="sun" class="w-4 h-4 text-amber-500"></i>`;
                if (window.lucide) lucide.createIcons();
            }
        };

        themeBtn.addEventListener('click', (e) => {
            e.preventDefault();
            toggleTheme();
            updateToggleUI();
        });

        window.addEventListener('themeChanged', () => {
            updateToggleUI();
        });
    }

    // Keyboard shortcut for search placeholder (bind once)
    const searchInput = document.getElementById('globalSearchInput');
    if (searchInput && !window.__clotherpSearchShortcutBound) {
        window.__clotherpSearchShortcutBound = true;
        window.addEventListener('keydown', (e) => {
            const activeSearch = document.getElementById('globalSearchInput');
            if (activeSearch && (e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
                e.preventDefault();
                activeSearch.focus();
            }
        });
    }
}

function showTopbarToast(msg, type = 'info') {
    let toast = document.getElementById('clotherp-toast');
    if (!toast) {
        toast = document.createElement('div');
        toast.id = 'clotherp-toast';
        toast.className = 'fixed bottom-6 right-6 z-50 bg-slate-900 text-slate-100 border border-slate-700 px-4 py-3 rounded-lg shadow-2xl flex items-center space-x-3 transition-all duration-300 transform translate-y-10 opacity-0 text-xs font-semibold';
        toast.innerHTML = `<span id="toast-message"></span>`;
        document.body.appendChild(toast);
    }
    const msgEl = document.getElementById('toast-message');
    if (msgEl) msgEl.textContent = msg;
    toast.classList.remove('translate-y-10', 'opacity-0');
    toast.classList.add('translate-y-0', 'opacity-100');
    clearTimeout(toast.__hideTimer);
    toast.__hideTimer = setTimeout(() => {
        toast.classList.add('translate-y-10', 'opacity-0');
        toast.classList.remove('translate-y-0', 'opacity-100');
    }, 2500);
}
