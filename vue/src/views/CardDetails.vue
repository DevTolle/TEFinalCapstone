<template>
  <div>
      <view-card />
  </div>
</template>

<script>
import viewCard from '../components/viewCard.vue'
import CardService from '../services/CardService.js';
export default {
  components: { viewCard },
  
  created(){
        console.log('created', this.$route)
        CardService.getCard(this.$route.params.id)
                .then(response => {
                    //this.card = response.data; 
                        console.log(response.data);
                
                })

    },

}
</script>

<style>

</style>