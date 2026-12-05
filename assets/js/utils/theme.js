// CLOTHERP - Enterprise Theme Controller (Light & Dark Mode)
const THEME_KEY = 'clotherp_theme';

export function getPreferredTheme() {
    const stored = localStorage.getItem(THEME_KEY);
    if (stored === 'light' || stored === 'dark') {
        return stored;
    }
    // Check OS preferred theme on first visit
    if (window.matchMedia && window.matchMedia('(prefers-color-scheme: light)').matches) {
        return 'light';
    }
    return 'dark'; // Default enterprise dark theme
}

export function getCurrentTheme() {
    return document.documentElement.classList.contains('dark') ? 'dark' : 'light';
}

export function isDarkMode() {
    return getCurrentTheme() === 'dark';
}

export function applyTheme(theme) {
    const isDark = theme === 'dark';
    const root = document.documentElement;

    if (isDark) {
        root.classList.add('dark');
        root.classList.remove('light');
        root.setAttribute('data-theme', 'dark');
        root.style.colorScheme = 'dark';
    } else {
        root.classList.remove('dark');
        root.classList.add('light');
        root.setAttribute('data-theme', 'light');
        root.style.colorScheme = 'light';
    }

    localStorage.setItem(THEME_KEY, theme);

    // Dispatch global custom event for charts, widgets, and dynamic components
    const event = new CustomEvent('themeChanged', {
        detail: { theme, isDark }
    });
    document.dispatchEvent(event);
    window.dispatchEvent(event);
}

export function toggleTheme() {
    const nextTheme = getCurrentTheme() === 'dark' ? 'light' : 'dark';
    applyTheme(nextTheme);
    return nextTheme;
}

export function initTheme() {
    const initialTheme = getPreferredTheme();
    applyTheme(initialTheme);

    // Watch OS system preference changes only if user hasn't explicitly selected one
    if (window.matchMedia) {
        window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', (e) => {
            if (!localStorage.getItem(THEME_KEY)) {
                applyTheme(e.matches ? 'dark' : 'light');
            }
        });
    }
}

// Auto-run immediately to prevent Flash of Unstyled Content (FOUC)
initTheme();
