import { Component } from '@angular/core';
import { Header } from './presentation/header/header';
import { Body } from './presentation/body/body';
import { Footer } from './presentation/footer/footer';

@Component({
  selector: 'app-root',
  imports: [Header, Body, Footer],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {}