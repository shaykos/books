
const baseURL = 'http://localhost:5041';

export function getAllAhutors() {
    fetch(`${baseURL}/api/Authors`, {
        method: 'GET'
    })
        .then(res => res.json())
        .then(data => {
            console.table(data);
            let authorsSelect = document.querySelector('#authors');
            data.forEach(author => {
                let option = document.createElement('option');
                option.value = author.authorID;
                option.innerText = author.authorName;
                authorsSelect.append(option);
            })
        })
        .catch(err => alert(err))
}