const baseURL = 'http://localhost:5041';

export function addBook(event){
    //מניעת רענון הדף
    event.preventDefault();

    //יצירת אובייקט של ספר שיישלח לשרת
    let book = {
        title: document.querySelector('#bookName').value,
        authorID: document.querySelector('#authors').value,
        bookID: 0,
        authorName: ""
    }

    //שליחת המידע למשרת
    fetch(`${baseURL}/api/Books`, {
        method: 'POST',
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(book)
    })
    .then(res => res.json())
    .then(data => alert(`הספר התווסף בהצלחה. קוד הספר החדש הוא: ${data}`))
    .catch(err => alert(err))

}