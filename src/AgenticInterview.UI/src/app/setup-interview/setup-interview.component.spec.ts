import { HttpErrorResponse } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { AuthService } from '../auth/auth.service';
import { InterviewApi } from '../interview/interview-api.service';
import { FakeApi, settle, user } from '../testing/fakes';
import { SetupInterviewComponent } from './setup-interview.component';

describe('SetupInterviewComponent', () => {
  const auth = { user: signal(user({ remainingInterviewsToday: 2 })), isFreeUser: signal(true), refresh: vi.fn() };

  let api: FakeApi;
  let fixture: ComponentFixture<SetupInterviewComponent>;

  const page = () => fixture.nativeElement as HTMLElement;
  const startButton = () => page().querySelector<HTMLButtonElement>('.start-button')!;

  async function select(id: string, file?: Partial<File>): Promise<void> {
    const input = page().querySelector<HTMLInputElement>(id)!;
    Object.defineProperty(input, 'files', { value: file ? [file] : [], configurable: true });
    input.dispatchEvent(new Event('change'));
    await settle();
    await fixture.whenStable();
  }

  async function start(): Promise<void> {
    startButton().click();
    await settle();
    await fixture.whenStable();
  }

  beforeEach(async () => {
    vi.clearAllMocks();
    auth.isFreeUser.set(true);
    api = new FakeApi();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideHttpClientTesting(),
        { provide: AuthService, useValue: auth },
        { provide: InterviewApi, useValue: api },
      ],
    });
    vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    fixture = TestBed.createComponent(SetupInterviewComponent);
    await fixture.whenStable();
  });

  it('shows the remaining interviews of the free plan', async () => {
    expect(page().textContent).toContain('2 of 3 free interviews');

    auth.isFreeUser.set(false);
    await fixture.whenStable();
    expect(page().textContent).not.toContain('free interviews');
  });

  it('needs both files', async () => {
    expect(startButton().disabled).toBe(true);

    await select('#resumeUpload', new File(['r'], 'resume.pdf'));
    await select('#jdUpload');
    expect(page().textContent).toContain('resume.pdf');
    expect(startButton().disabled).toBe(true);

    startButton().disabled = false;
    await start();
    expect(api.start).not.toHaveBeenCalled();
  });

  it('starts the interview and opens the room', async () => {
    await select('#resumeUpload', new File(['r'], 'resume.pdf'));
    await select('#jdUpload', new File(['j'], 'job.txt'));
    await start();

    const [resume, jobDescription] = api.start.mock.calls[0] as unknown as [File, File];
    expect([resume.name, jobDescription.name]).toEqual(['resume.pdf', 'job.txt']);
    expect(auth.refresh).toHaveBeenCalled();
    expect(TestBed.inject(Router).navigate).toHaveBeenCalledWith(['/interview', 'session-1']);
  });

  it('accepts pasted text and passes on what should be practiced', async () => {
    const enter = async (selector: string, value: string) => {
      const field = page().querySelector<HTMLInputElement>(selector)!;
      field.value = value;
      field.dispatchEvent(new Event('input'));
      await fixture.whenStable();
    };
    const paste = [...page().querySelectorAll('button')].filter((button) => button.textContent === 'Paste text');
    paste.forEach((button) => button.click());
    await fixture.whenStable();
    expect(startButton().disabled).toBe(true);

    await enter('#resumeUploadText', 'Ten years of C#.');
    await enter('#jdUploadText', 'We build services.');
    await enter('#jdUploadName', 'Senior/Lead Developer');
    await enter('select', 'SystemDesign');
    await start();

    const [resume, job, preferences] = api.start.mock.calls[0] as unknown as [File, File, object];
    expect([resume.name, await resume.text()]).toEqual(['Resume.txt', 'Ten years of C#.']);
    expect([job.name, await job.text()]).toEqual(['Senior Lead Developer.txt', 'We build services.']);
    expect(preferences).toEqual({
      focus: 'SystemDesign',
      level: 'Mid',
      style: 'Friendly',
      length: 'Full',
      mode: 'Practice',
    });

    [...page().querySelectorAll('button')].find((button) => button.textContent === 'Upload a file')!.click();
    await fixture.whenStable();
    expect(startButton().disabled).toBe(true);
  });

  it('retries with the same key, and uses a new one for other files', async () => {
    api.start.mockRejectedValueOnce(new HttpErrorResponse({ status: 422, error: { detail: 'No text found.' } }));
    await select('#resumeUpload', new File(['r'], 'resume.pdf'));
    await select('#jdUpload', new File(['j'], 'job.txt'));

    await start();
    expect(page().querySelector('.error-message')!.textContent).toContain('No text found.');
    await start();
    await select('#resumeUpload', new File(['r2'], 'other.pdf'));
    expect(page().querySelector('.error-message')).toBeNull();
    await start();

    const keys = api.start.mock.calls.map((call) => (call as unknown[])[3]);
    expect(keys[1]).toBe(keys[0]);
    expect(keys[2]).not.toBe(keys[0]);
  });

  it('shows progress while the files are processed', async () => {
    let finish!: (id: string) => void;
    api.start.mockReturnValueOnce(new Promise((resolve) => (finish = resolve)));
    await select('#resumeUpload', new File(['r'], 'resume.pdf'));
    await select('#jdUpload', new File(['j'], 'job.txt'));

    await start();
    expect(startButton().disabled).toBe(true);
    expect(startButton().textContent).toContain('Reading your documents');

    finish('session-1');
    await settle();
    await fixture.whenStable();
    expect(startButton().disabled).toBe(false);
  });

  it('rejects files that are too large or locked', async () => {
    await select('#resumeUpload', { name: 'huge.pdf', size: 6 * 1024 * 1024 });
    expect(page().textContent).toContain('"huge.pdf" is larger than 5 MB');

    await select('#resumeUpload', {
      name: 'locked.docx',
      size: 1,
      arrayBuffer: () => Promise.reject(new Error('locked')),
    });
    expect(page().textContent).toContain('"locked.docx" cannot be read');
  });
});
