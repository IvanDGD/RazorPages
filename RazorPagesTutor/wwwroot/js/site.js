document.querySelectorAll('input, textarea').forEach(el => {
    el.addEventListener('invalid', (e) => {
        e.target.classList.add('input-validation-error');
    });

    el.addEventListener('input', () => {
        el.classList.remove('input-validation-error');
    });
});

const openFormBtn = document.getElementById('openFormBtn');
const closeFormBtn = document.getElementById('closeFormBtn');
const noteForm = document.getElementById('noteForm');

openFormBtn.addEventListener('click', () => {
    noteForm.style.display = "block";
});

closeFormBtn.addEventListener('click', () => {
    noteForm.style.display = "none";
});