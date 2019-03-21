import {LogManager, autoinject} from "aurelia-framework";
import {RouterConfiguration, Router} from 'aurelia-router';

export var log = LogManager.getLogger('app.banks.create');

@autoinject
export class Create {

  constructor(){
    log.debug('constructor');
  }
}
