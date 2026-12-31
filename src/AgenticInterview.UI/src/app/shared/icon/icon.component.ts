import { Component, input } from '@angular/core';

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
  imports: [],
  templateUrl: './icon.component.html',
  styleUrl: './icon.component.css',
})
export class IconComponent {
  readonly name = input<IconName>('sparkles');
  readonly size = input<number | string>(20);
  readonly color = input<string>('');
  readonly strokeWidth = input<number | string>(2);
  readonly svgClass = input<string>('');
}
