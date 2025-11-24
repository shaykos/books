import {addBook} from './books.js';
import { getAllAhutors } from './author.js';

//לאחר טעינת הדף
getAllAhutors();

document.querySelector('#addBook').addEventListener('submit', addBook);