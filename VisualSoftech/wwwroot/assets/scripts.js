


const apiBase = '';
const loginPath = '/api/Auth/login';
const registerPath = '/api/Auth/register';
const studentsPath = '/api/Students';


function saveToken(token) { localStorage.setItem('vs_token', token); }
function getToken() { return localStorage.getItem('vs_token'); }
function removeToken() { localStorage.removeItem('vs_token'); }



document.addEventListener("DOMContentLoaded", function () {
    const token = getToken();


    if (!token && !window.location.href.includes('login.html')) {
        window.location.href = 'login.html';
    }

    if (token && window.location.href.includes('login.html')) {
        window.location.href = 'index.html';
    }
});



function ajax(opts) {
    opts.headers = opts.headers || {};
    const token = getToken();
    if (token) opts.headers['Authorization'] = 'Bearer ' + token;
    return $.ajax(opts);
}


function handleAjaxError(xhr) {
    console.error('AJAX Error:', xhr);

    if (xhr.status === 401 || xhr.status === 403) {
        Swal.fire({
            icon: 'warning',
            title: 'Session expired',
            text: 'Please login again.'
        }).then(() => {
            removeToken();
            window.location = 'login.html';
        });
    } else {
        let msg = 'Something went wrong';
        try { msg = xhr.responseJSON?.message || xhr.responseText || msg; } catch (e) { }
        Swal.fire({ icon: 'error', title: 'Error', text: String(msg).slice(0, 200) });
    }
}



function doLogin(username, password) {
    return $.ajax({
        url: apiBase + loginPath,
        method: 'POST',
        contentType: 'application/json',
      
        data: JSON.stringify({ username: username, passwordHash: password })
    });
}



function doRegister(username, password) {
    return $.ajax({
        url: apiBase + registerPath,
        method: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({ username: username, passwordHash: password })
    });
}



function fetchStudents() {
    return ajax({ url: apiBase + studentsPath, method: 'GET' });
}

function fetchStudent(id) {
    return ajax({ url: apiBase + studentsPath + '/' + id, method: 'GET' });
}

function createStudent(formData) {
    return $.ajax({
        url: apiBase + studentsPath,
        method: 'POST',
        data: formData,
        processData: false,
        contentType: false,
        headers: { 'Authorization': 'Bearer ' + getToken() }
    });
}

function updateStudent(id, formData) {
    return $.ajax({
        url: apiBase + studentsPath + '/' + id,
        method: 'PUT',
        data: formData,
        processData: false,
        contentType: false,
        headers: { 'Authorization': 'Bearer ' + getToken() }
    });
}

function deleteStudent(id) {
    return ajax({ url: apiBase + studentsPath + '/' + id, method: 'DELETE' });
}



function addSubjectRow(container, value = '') {
    const row = $(`<div class="subject-row">
        <input type="text" class="sub-input" placeholder="Subject name" value="${value}">
        <button type="button" class="btn btn-secondary remove-sub">Delete</button>
    </div>`);
    container.append(row);
    row.find('.remove-sub').on('click', () => row.remove());
}

function gatherSubjects(container) {
    const arr = [];
    container.find('.sub-input').each(function () {
        const v = $(this).val()?.trim();
        if (v) arr.push(v);
    });
    return arr;
}

function ensureLogin() {
    const token = getToken();
    if (!token) {
        window.location = 'login.html';
        return false;
    }
    return true;
}


