// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
const sidebar = document.querySelector(".sidebar");
const sidebarToggleBtn = document.querySelectorAll(".sidebar-toggle");
const themeToggleBtn = document.querySelector(".theme-toggle");
const themeIcon = themeToggleBtn.querySelector(".theme-icon");

// Updates the theme icon based on current theme and sidebar state
const updateThemeIcon = () => {
    const isDark = document.body.classList.contains("dark-theme");

    themeIcon.textContent = sidebar.classList.contains("collapsed")
        ? (isDark ? "light_mode" : "dark_mode")
        : "dark_mode";
};

// Apply dark theme if saved or system prefers
const savedTheme = localStorage.getItem("theme");
const systemPrefersDark = window.matchMedia("(prefers-color-scheme: dark)").matches;
const shouldUseDarkTheme = savedTheme === "dark" || (!savedTheme && systemPrefersDark);

document.body.classList.toggle("dark-theme", shouldUseDarkTheme);



updateThemeIcon();  // Sets the correct icon when the page loads

// Toggle the sidebar and save its desktop state
sidebarToggleBtn.forEach((btn) => {
    btn.addEventListener("click", () => {
        const isCollapsed = sidebar.classList.toggle("collapsed");
        if (window.innerWidth > 768) {
            localStorage.setItem("sidebarCollapsed", String(isCollapsed));
        }

        updateThemeIcon();
    });
});

// Toggle between themes on theme button click
themeToggleBtn.addEventListener("click", () => {
    const isDark = document.body.classList.toggle("dark-theme");

    localStorage.setItem("theme", isDark ? "dark" : "light");
    updateThemeIcon();
});
