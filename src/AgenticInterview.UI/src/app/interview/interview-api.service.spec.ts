import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { interview, message } from '../testing/fakes';
import { InterviewApi } from './interview-api.service';

describe('InterviewApi', () => {
  let api: InterviewApi;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClientTesting()] });
    api = TestBed.inject(InterviewApi);
    http = TestBed.inject(HttpTestingController);
  });

  it('uploads both files with an idempotency key', () => {
    void api.start(new File(['r'], 'resume.pdf'), new File(['j'], 'job.txt'), interview().configuration, 'key-1');

    const { request } = http.expectOne({ method: 'POST', url: '/api/interviews' });
    expect(request.headers.get('X-Idempotency-Key')).toBe('key-1');
    expect((request.body.get('resume') as File).name).toBe('resume.pdf');
    expect((request.body.get('jobDescription') as File).name).toBe('job.txt');
    expect(request.body.get('focus')).toBe('Mixed');
  });

  it('returns the id of the new interview', async () => {
    const id = api.start(new File([], 'a.txt'), new File([], 'b.txt'), interview().configuration, 'key');
    http.expectOne('/api/interviews').flush({ sessionId: 'session-1' });

    expect(await id).toBe('session-1');
  });

  it('reads interviews', async () => {
    const [details, messages, active] = [api.get('1'), api.getMessages('1'), api.getActive()];
    http.expectOne('/api/interviews/1').flush(interview());
    http.expectOne('/api/interviews/1/messages').flush([message('Candidate', 'Hi')]);
    http.expectOne('/api/interviews/active').flush([]);

    expect((await details).candidateName).toBe('Ada');
    expect(await messages).toHaveLength(1);
    expect(await active).toEqual([]);
    expect(api.reportUrl('1')).toBe('/api/interviews/1/report');
  });

  it('deletes an interview', async () => {
    const done = api.delete('1');
    http.expectOne({ method: 'DELETE', url: '/api/interviews/1' }).flush(null);
    await done;
  });

  it('terminates with a reason', async () => {
    const done = api.terminate('1', 'No-show');
    const request = http.expectOne({ method: 'POST', url: '/api/interviews/1/terminate' });
    expect(request.request.body).toEqual({ reason: 'No-show' });
    request.flush(null);
    await done;
  });
});
