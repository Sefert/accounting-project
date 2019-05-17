import {inject} from 'aurelia-framework';
import {DialogController} from 'aurelia-dialog';

//https://aurelia.io/docs/plugins/dialog#using-the-plugin
@inject(DialogController)
export class Prompt {
  controller: DialogController;
  model: any;

  constructor(controller : DialogController) {
    this.controller = controller
  }

  activate(model : any) {
    this.model = model
  }

}
