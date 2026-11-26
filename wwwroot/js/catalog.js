// Keep the Day 2 change interaction. A normal GET submits the current selection;
// the controller filters the database and Razor renders the next page.
const category = document.querySelector('#category');
category?.addEventListener('change', () => category.form.requestSubmit());
