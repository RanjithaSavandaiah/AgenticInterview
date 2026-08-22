import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

export type IconName =
  | 'logo'
  | 'sparkles'
  | 'brain'
  | 'cpu'
  | 'bot'
  | 'mic'
  | 'shield-check'
  | 'lock'
  | 'code'
  | 'terminal'
  | 'bar-chart'
  | 'line-chart'
  | 'target'
  | 'file-text'
  | 'file-up'
  | 'file-search'
  | 'briefcase'
  | 'arrow-right'
  | 'arrow-left'
  | 'check'
  | 'x'
  | 'zap'
  | 'mail'
  | 'message-square'
  | 'bug'
  | 'lightbulb'
  | 'check-circle'
  | 'clock'
  | 'globe'
  | 'scale'
  | 'gift'
  | 'spinner'
  | 'alert-triangle'
  | 'user'
  | 'layers';

@Component({
  selector: 'app-icon',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './icon.component.html',
  styleUrls: ['./icon.component.css']
})
export class IconComponent {
  @Input() name: IconName = 'sparkles';
  @Input() size: number | string = 20;
  @Input() color: string = '';
  @Input() strokeWidth: number | string = 2;
  @Input() svgClass: string = '';
}
