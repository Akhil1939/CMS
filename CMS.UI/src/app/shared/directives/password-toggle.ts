import { Directive, ElementRef, HostListener, OnInit, Renderer2 } from '@angular/core';

@Directive({
  selector: '[appPasswordToggle]'
})
export class PasswordToggle {
  private input!: HTMLInputElement;
  private icon!: HTMLElement;
  private isVisible = false;

  constructor(private el: ElementRef, private renderer: Renderer2) {}

  ngAfterViewInit(): void {
    this.input = this.el.nativeElement.querySelector('input');
    this.icon = this.el.nativeElement.querySelector('mat-icon');

    if (!this.input || !this.icon) {
      console.warn('PasswordToggleDirective: Missing input or mat-icon');
      return;
    }

    // Ensure pointer cursor
    this.renderer.setStyle(this.icon, 'cursor', 'pointer');
  }

  @HostListener('click', ['$event'])
  handleClick(event: Event) {
    const target = event.target as HTMLElement;
    if (target.tagName.toLowerCase() === 'mat-icon') {
      this.togglePassword();
    }
  }

  private togglePassword() {
    this.isVisible = !this.isVisible;
    this.input.type = this.isVisible ? 'text' : 'password';
    this.icon.textContent = this.isVisible ? 'visibility' : 'visibility_off';
  }
}
