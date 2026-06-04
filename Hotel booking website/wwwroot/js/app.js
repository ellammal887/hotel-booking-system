// Global Application Config & State Helpers
const API_URL = '/api';

// Toast Notifications
function showToast(message, type = 'success') {
    let container = document.querySelector('.toast-container');
    if (!container) {
        container = document.createElement('div');
        container.className = 'toast-container';
        document.body.appendChild(container);
    }

    const toast = document.createElement('div');
    toast.className = `toast ${type}`;
    
    // Add simple icon based on type
    const icon = type === 'success' ? '✓' : '✗';
    toast.innerHTML = `<span>${icon}</span> <span>${message}</span>`;
    
    container.appendChild(toast);

    // Auto-remove toast after 4 seconds
    setTimeout(() => {
        toast.style.opacity = '0';
        toast.style.transform = 'translateY(10px)';
        toast.style.transition = 'all 0.3s ease';
        setTimeout(() => toast.remove(), 300);
    }, 4000);
}

// User Session State Management
function saveSession(authData) {
    localStorage.setItem('token', authData.token);
    localStorage.setItem('username', authData.username);
    localStorage.setItem('role', authData.role);
    localStorage.setItem('name', authData.name);
    localStorage.setItem('email', authData.email);
}

function clearSession() {
    localStorage.removeItem('token');
    localStorage.removeItem('username');
    localStorage.removeItem('role');
    localStorage.removeItem('name');
    localStorage.removeItem('email');
}

function getSession() {
    return {
        token: localStorage.getItem('token'),
        username: localStorage.getItem('username'),
        role: localStorage.getItem('role'),
        name: localStorage.getItem('name'),
        email: localStorage.getItem('email')
    };
}

function isAuthenticated() {
    return !!localStorage.getItem('token');
}

function isAdmin() {
    return localStorage.getItem('role') === 'Admin';
}

// Global Custom Fetch Wrapper
async function apiFetch(endpoint, options = {}) {
    const session = getSession();
    
    // Set headers
    const headers = {
        'Content-Type': 'application/json',
        ...options.headers
    };

    if (session.token) {
        headers['Authorization'] = `Bearer ${session.token}`;
    }

    const config = {
        ...options,
        headers
    };

    try {
        const response = await fetch(`${API_URL}${endpoint}`, config);
        
        // Handle 401 Unauthorized
        if (response.status === 401) {
            clearSession();
            showToast('Session expired. Please log in again.', 'error');
            setTimeout(() => {
                window.location.href = '/login.html';
            }, 1500);
            throw new Error('Unauthorized');
        }

        // Return empty if 204 No Content
        if (response.status === 204) {
            return null;
        }

        const data = await response.json();
        
        if (!response.ok) {
            // Throw API validation or bad request message
            const errorMsg = typeof data === 'string' ? data : (data.message || data.title || response.statusText);
            throw new Error(errorMsg);
        }

        return data;
    } catch (err) {
        console.error(`API Fetch Error [${endpoint}]:`, err);
        throw err;
    }
}

// Navigation & Layout Injection
function renderHeader() {
    const headerEl = document.getElementById('main-header');
    if (!headerEl) return;

    const session = getSession();
    const isUserLoggedIn = isAuthenticated();

    let userNavigation = '';

    if (isUserLoggedIn) {
        userNavigation = `
            <div class="user-menu">
                <span class="user-name">Hello, <strong>${session.name}</strong></span>
                <ul class="nav-links">
                    <li><a href="/index.html">Search</a></li>
                    <li><a href="/wishlist.html">Wishlist</a></li>
                    <li><a href="/booking-history.html">My Bookings</a></li>
                    ${session.role === 'Admin' ? '<li><a href="/admin.html" class="nav-btn primary" style="padding: 0.35rem 0.75rem; font-size: 0.85rem;">Admin Panel</a></li>' : ''}
                    <li><button onclick="handleLogout()" class="nav-btn secondary">Logout</button></li>
                </ul>
            </div>
        `;
    } else {
        userNavigation = `
            <ul class="nav-links">
                <li><a href="/index.html">Search Hotels</a></li>
                <li><a href="/login.html" class="nav-btn secondary">Sign In</a></li>
                <li><a href="/register.html" class="nav-btn primary">Register</a></li>
            </ul>
        `;
    }

    headerEl.innerHTML = `
        <div class="header-container">
            <a href="/index.html" class="logo">
                <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round" style="color:var(--accent)"><path d="m3 9 9-7 9 7v11a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z"/><polyline points="9 22 9 12 15 12 15 22"/></svg>
                Booking<span>Sphere</span>
            </a>
            <nav>
                ${userNavigation}
            </nav>
        </div>
    `;
}

function renderFooter() {
    const footerEl = document.getElementById('main-footer');
    if (!footerEl) return;

    footerEl.innerHTML = `
        <div class="footer-container">
            <div class="footer-section">
                <h4>BookingSphere</h4>
                <p style="margin-top:0.5rem; font-size:0.85rem;">Making travel booking seamless, secure, and delightful. Powered by modern ASP.NET Core & Vanilla JS.</p>
            </div>
            <div class="footer-section">
                <h4>Destinations</h4>
                <ul>
                    <li><a href="/index.html?location=New%20York">New York</a></li>
                    <li><a href="/index.html?location=Miami">Miami</a></li>
                    <li><a href="/index.html?location=Denver">Denver</a></li>
                </ul>
            </div>
            <div class="footer-section">
                <h4>Support</h4>
                <ul>
                    <li><a href="#">Help Center</a></li>
                    <li><a href="#">Terms of Service</a></li>
                    <li><a href="#">Privacy Policy</a></li>
                </ul>
            </div>
            <div class="footer-section">
                <h4>Admin Access</h4>
                <ul>
                    <li><a href="/login.html">Admin Login</a></li>
                    <li><a href="/admin.html">Dashboard Portal</a></li>
                </ul>
            </div>
        </div>
        <div class="footer-bottom">
            <p>&copy; ${new Date().getFullYear()} BookingSphere. All rights reserved.</p>
            <p>Designed with ❤️ for premium customer experiences.</p>
        </div>
    `;
}

function handleLogout() {
    clearSession();
    showToast('Logged out successfully.', 'success');
    setTimeout(() => {
        window.location.href = '/index.html';
    }, 1000);
}

// Auto-run layout rendering on document load
document.addEventListener('DOMContentLoaded', () => {
    renderHeader();
    renderFooter();
});
