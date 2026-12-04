const btnList = document.querySelector(".btn-list");
const sidebar = document.querySelector(".sidebar-cont");
const overlay = document.querySelector("#sidebar-overlay");

btnList.addEventListener("click", () => {
  sidebar.classList.toggle("active");
  overlay.classList.toggle("active");
});

overlay.addEventListener("click", () => {
  sidebar.classList.remove("active");
  overlay.classList.remove("active");
});

const sidebarlinks = document.querySelectorAll("a");

sidebarlinks.forEach((link) => {
  link.addEventListener("click", () => {
    if (window.matchMedia("(max-width:1024px)").matches) {
      sidebar.classList.remove("active");
      overlay.classList.remove("active");
    }
  });
});
