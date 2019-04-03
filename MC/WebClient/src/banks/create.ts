import {LogManager, autoinject, View} from "aurelia-framework";
import {RouterConfiguration, NavigationInstruction, Router} from 'aurelia-router';
import {BankService} from "../services/bank-service";
import {IBank} from "../interfaces/IBank";
import {json} from "aurelia-fetch-client";

export var log = LogManager.getLogger('app.banks.create');

@autoinject
export class Create {
  
  private bank: IBank;

  constructor(private router: Router, private bankService: BankService){
    log.debug('constructor');
  }
  
  //====== View Methods ======
  submit(): void{
    log.debug('bank', this.bank)
    this.bankService.create(this.bank).then(
      response =>{
        if (response.status == 201) {
          this.router.navigateToRoute('banksIndex');
        }else {
          log.error('Error in response', response);
        }
      }
    );
  }
  // ====== Lifecycle events =======
  created(owningView: View, myView: View){
    log.debug('created');
  }

  bind(bindingContext: Object, overrideContext: Object){
    log.debug('bind');
  }

  attached(){
    log.debug('attached');
    this.bankService.fetchAll().then(
      jsonData => {
        //this.bank = jsonData;
      }
    );

  }

  detached(){
    log.debug('detached');
  }
}
