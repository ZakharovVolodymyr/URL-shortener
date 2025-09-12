import { Component, OnInit } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { tap, catchError, map } from 'rxjs/operators';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
})
export class AppComponent implements OnInit {
  currentView: 'links' | 'login' | 'register' | 'about' = 'links';
  changeView(view: 'links' | 'login' | 'register' | 'about') 
  {
    this.currentView = view;
  }

  private apiUrl = 'https://localhost:7189';
  shortUrlBase = 'https://localhost:7189/go/';

	isLoggedIn: boolean = false;
	user = { login: '', password: '' };
	loggedInUserLogin: string | null = null;
	private token: string | null = null;
	loginFailed = false;
	registrationSuccess = false;
	registrationFailed = false;

  // links: any[] = [];
  // newLink = { id: 0, url: '', shortenedUrl: 'null' };
  // loadingLinks = false;

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.token = localStorage.getItem('authToken');
    this.isLoggedIn = !!this.token;
    this.getLinks();
  }

  // --- Методы для работы с авторизацией ---

	login(): void {
	  this.http.get<any>(`${this.apiUrl}/userRoute/${this.user.login}?password=${this.user.password}`).pipe(
		tap(res => {
		  if (res) {
			// Устанавливаем логин текущего пользователя и сохраняем его в localStorage
			this.loggedInUserLogin = this.user.login; 
			localStorage.setItem('loggedInUserLogin', this.loggedInUserLogin);
			
			this.token = 'your-placeholder-token-for-testing'; 
			localStorage.setItem('authToken', this.token);
			this.isLoggedIn = true;
			this.changeView('links');
			this.loginFailed = false;
		  } else {
			this.loginFailed = true;
		  }
		}),
		catchError(err => {
		  console.error('Login error:', err);
		  this.loginFailed = true;
		  return of(null);
		})
	  ).subscribe();
	}

  register(): void {
    this.http.post<any>(`${this.apiUrl}/userRoute`, this.user).pipe(
      tap(() => {
        this.registrationSuccess = true;
        this.registrationFailed = false;
        setTimeout(() => this.changeView('login'), 2000);
      }),
      catchError(err => {
        console.error('Registration error:', err);
        this.registrationFailed = true;
        return of(null);
      })
    ).subscribe();
  }

  logout(): void {
    this.token = null;
    localStorage.removeItem('authToken');
    this.isLoggedIn = false;
    this.changeView('login');
  }

  // --- Методы для работы со ссылками ---

  // getLinks(): void {
    // this.loadingLinks = true;
    // this.http.get<any[]>(`${this.apiUrl}/shorturl`).pipe(
      // tap(res => {
        // this.links = res;
        // this.loadingLinks = false;
      // }),
      // catchError(err => {
        // console.error('Ошибка при получении ссылок:', err);
        // this.loadingLinks = false;
        // return of([]);
      // })
    // ).subscribe();
  // }

	// selectedFile: File | null = null;

	// onFileSelected(event: Event) {
	  // const input = event.target as HTMLInputElement;
	  // if (input.files && input.files.length > 0) {
		// this.selectedFile = input.files[0];
		// console.log("Выбран файл:", this.selectedFile.name);
	  // }
	// }

	// addLink() {
	  // if (!this.selectedFile) {
		// console.error("Файл не выбран!");
		// return;
	  // }

	  // console.log("Отправка файла:", this.selectedFile.name);

	  // const formData = new FormData();
	  // formData.append('file', this.selectedFile);

	  // this.http.post(`${this.apiUrl}/shorturl`, formData).subscribe({
		// next: (response) => {
		  // console.log("Ответ от сервера:", response);
		  // this.selectedFile = null;
		  // (document.getElementById('fileInput') as HTMLInputElement).value = ''; // сбрасываем input
		  // this.getLinks();
		// },
		// error: (error) => {
		  // console.error("Ошибка при отправке запроса:", error);
		// }
	  // });
	// }
	
	// deleteLink(id: number): void {
	  // if (!this.token) {
		// console.error('Токен отсутствует');
		// return;
	  // }

	  // const headers = new HttpHeaders({
		// 'Authorization': `Bearer ${this.token}`
	  // });

	  // this.http.delete(`${this.apiUrl}/shorturl/${id}`, { headers: headers }).subscribe({
		// next: () => {
		  // console.log(`Ссылка с id ${id} удалена.`);
		  // this.getLinks();
		// },
		// error: (error) => {
		  // console.error(`Ошибка при удалении ссылки с id ${id}:`, error);
		// }
	  // });
	// }

	links: any[] = [];
	loadingLinks = false;
	selectedFile: File | null = null;

	getLinks(): void {
	  this.loadingLinks = true;
	  this.http.get<any[]>(`${this.apiUrl}/shorturl`).pipe(
		tap(res => {
		  this.links = res;
		  this.loadingLinks = false;
		}),
		catchError(err => {
		  console.error('Ошибка при получении данных:', err);
		  this.loadingLinks = false;
		  return of([]);
		})
	  ).subscribe();
	}

	onFileSelected(event: Event) {
	  const input = event.target as HTMLInputElement;
	  if (input.files && input.files.length > 0) {
		this.selectedFile = input.files[0];
		console.log("Выбран файл:", this.selectedFile.name);
	  }
	}

	addLink() {
	  if (!this.selectedFile) {
		console.error("Файл не выбран!");
		return;
	  }

	  console.log("Отправка CSV файла:", this.selectedFile.name);

	  const formData = new FormData();
	  formData.append('file', this.selectedFile);

	  this.http.post<any[]>(`${this.apiUrl}/shorturl`, formData).subscribe({
		next: (response) => {
		  console.log("Ответ от сервера:", response);
		  this.selectedFile = null;
		  (document.getElementById('fileInput') as HTMLInputElement).value = ''; // сбрасываем input
		  this.getLinks();
		},
		error: (error) => {
		  console.error("Ошибка при загрузке CSV:", error);
		}
	  });
	}

	deleteLink(id: number): void {
	  if (!this.token) {
		console.error('Токен отсутствует');
		return;
	  }

	  const headers = new HttpHeaders({
		'Authorization': `Bearer ${this.token}`
	  });

	  this.http.delete(`${this.apiUrl}/shorturl/${id}`, { headers }).subscribe({
		next: () => {
		  console.log(`Запись с id ${id} удалена.`);
		  this.getLinks();
		},
		error: (error) => {
		  console.error(`Ошибка при удалении записи с id ${id}:`, error);
		}
	  });
	}

}