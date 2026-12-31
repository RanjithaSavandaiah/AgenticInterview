import { ComponentFixture, TestBed } from '@angular/core/testing';
import { InterviewApi } from '../interview/interview-api.service';
import { InterviewHub } from '../interview/interview-hub.service';
import { FakeApi, FakeHub, interview, message, settle } from '../testing/fakes';
import { HrDashboard } from './hr-dashboard';

describe('HrDashboard', () => {
  const waiting = {
    sessionId: 'session-1',
    candidateName: 'Ada',
    jobTitle: 'Developer',
    status: 'NotStarted',
    strikeCount: 0,
    createdAtUtc: '2026-03-10T09:00:00Z',
  };

  let hub: FakeHub;
  let api: FakeApi;
  let fixture: ComponentFixture<HrDashboard>;

  const page = () => fixture.nativeElement as HTMLElement;
  const text = () => page().textContent!.replace(/\s+/g, ' ');
  const refresh = async () => {
    await settle();
    await fixture.whenStable();
  };
  const click = async (selector: string) => {
    page().querySelector<HTMLElement>(selector)!.click();
    await refresh();
  };

  beforeEach(async () => {
    hub = new FakeHub();
    api = new FakeApi();
    api.getActive.mockResolvedValue([waiting, { ...waiting, sessionId: 'session-2', status: 'InProgress' }]);
    TestBed.configureTestingModule({
      providers: [
        { provide: InterviewHub, useValue: hub },
        { provide: InterviewApi, useValue: api },
      ],
    });
    fixture = TestBed.createComponent(HrDashboard);
    await refresh();
  });

  it('lists the running interviews', () => {
    expect(text()).toContain('2 active');
    expect(text()).toContain('Waiting since');
    expect(text()).toContain('Live since');
    expect(text()).toContain('Select an interview');
  });

  it('follows the selected interview including internal notes', async () => {
    await click('.session');
    expect(hub.observe).toHaveBeenCalledWith('session-1');
    expect(text()).toContain('No messages yet.');
    expect(text()).toContain('No code has been submitted.');
    expect(text()).toContain('Notes appear after the first answer.');

    hub.handlers.messagePosted(message('Candidate', 'Hello'));
    hub.handlers.messagePosted(message('Fact Checker', 'That is wrong.', { audience: 'Recruiters' }));
    hub.handlers.codeUpdated('return 42;');
    hub.handlers.summaryUpdated('Speaks clearly.');
    hub.handlers.strikeRecorded(1, 3);
    await refresh();

    expect(page().querySelectorAll('.transcript p')).toHaveLength(2);
    expect(page().querySelector('.internal')!.textContent).toContain('That is wrong.');
    expect(text()).toContain('return 42;');
    expect(text()).toContain('Speaks clearly.');
    expect(page().querySelector('.metric.warning')!.textContent).toContain('1/3');
  });

  it('terminates with a reason', async () => {
    await click('.session');
    const reason = page().querySelector<HTMLInputElement>('input[name=reason]')!;
    const submit = () => page().querySelector('form')!.dispatchEvent(new Event('submit'));
    reason.value = ' No-show ';
    reason.dispatchEvent(new Event('input'));

    api.terminate.mockRejectedValueOnce(new Error('Not possible'));
    submit();
    await refresh();
    expect(text()).toContain('Not possible');
    expect(reason.value).toBe(' No-show ');

    api.getActive.mockResolvedValue([]);
    submit();
    await refresh();
    expect(api.terminate).toHaveBeenLastCalledWith('session-1', 'No-show');
    expect(text()).toContain('0 active');
    expect(text()).toContain('No interviews are running.');
  });

  it('shows the result once the interview has ended', async () => {
    const evaluation = { technicalScore: 90, behavioralScore: 80, compositeScore: 87, recommendation: 'Hire.' };
    api.get.mockResolvedValue(interview({ status: 'Completed', evaluation }));
    await click('.session');

    expect(text()).toContain('87');
    expect(text()).toContain('Hire.');
    expect(page().querySelector('form')).toBeNull();
  });

  it('reports loading problems', async () => {
    api.getActive.mockRejectedValueOnce(new Error('offline'));
    await click('.refresh-btn');
    expect(text()).toContain('could not be loaded');

    api.get.mockRejectedValue(new Error('gone'));
    await click('.session');
    expect(text()).toContain('could not be opened');
  });

  it('disconnects when it is closed', () => {
    fixture.destroy();
    expect(hub.disconnect).toHaveBeenCalled();
  });
});
