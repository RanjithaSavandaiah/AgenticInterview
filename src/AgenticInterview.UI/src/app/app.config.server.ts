import { ApplicationConfig, mergeApplicationConfig } from '@angular/core';
import { provideServerRendering, withRoutes } from '@angular/ssr';
import { appConfig } from './app.config';
import { serverRoutes } from './app.routes.server';

const prerenderingConfig: ApplicationConfig = {
  providers: [provideServerRendering(withRoutes(serverRoutes))],
};

/** Only used by the build, which turns every public page into an HTML file. There is no Node server in production. */
export const serverConfig = mergeApplicationConfig(appConfig, prerenderingConfig);
